import {
  useCallback,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from 'react';
import { useAuth } from '@/features/auth/model/useAuth';
import {
  CartContext,
  type CartContextValue,
  type CartItem,
  type CheckoutInput,
  type DeliverySettings,
  type OrderRecord,
  type PaymentMethod,
} from './useCart';

const DELIVERY_LABELS: Record<DeliverySettings['method'], string> = {
  lumo_store: 'Самовивіз з наших магазинів Lumo',
  lumo_pickup: 'Самовивіз з точки видачі Lumo',
  lumo_courier: "Кур'єр на вашу адресу",
  lumo_locker: 'Самовивіз з поштомату Lumo',
  np_branch: 'Самовивіз з Нової пошти',
  np_locker: 'Самовивіз з поштоматів Нової пошти',
};

const PAYMENT_LABELS: Record<PaymentMethod, string> = {
  cod: 'Оплата при отриманні',
  pay_now: 'Оплата зараз',
  bank_individual: 'Безготівковий для фізичних осіб',
  bank_business: 'Безготівковий для юридичних осіб',
  installments: 'Кредит та оплата частинами',
};

const DEFAULT_DELIVERY: DeliverySettings = {
  method: 'lumo_store',
  city: 'Вінниця',
  address: '',
  branch: 'Відділення № 25',
};

function getUserScope(user: unknown): string {
  if (!user || typeof user !== 'object') return 'guest';
  const record = user as { id?: string | number; email?: string };
  return String(record.id ?? record.email ?? 'guest');
}

function readJson<T>(key: string, fallback: T): T {
  try {
    const raw = localStorage.getItem(key);
    if (!raw) return fallback;
    return JSON.parse(raw) as T;
  } catch {
    return fallback;
  }
}

interface ScopedCartProviderProps {
  scope: string;
  children: ReactNode;
}

function ScopedCartProvider({ scope, children }: ScopedCartProviderProps) {
  const cartKey = `lumo_cart_${scope}`;
  const ordersKey = `lumo_orders_${scope}`;
  const prefsKey = `lumo_prefs_${scope}`;

  const [items, setItems] = useState<CartItem[]>(() => readJson<CartItem[]>(cartKey, []));
  const [orders, setOrders] = useState<OrderRecord[]>(() =>
    readJson<OrderRecord[]>(ordersKey, [])
  );
  const [promoCode, setPromoCode] = useState('');

  const [prefs, setPrefs] = useState<{
    delivery: DeliverySettings;
    payment: PaymentMethod;
  }>(() =>
    readJson(prefsKey, {
      delivery: DEFAULT_DELIVERY,
      payment: 'cod' as PaymentMethod,
    })
  );

  useEffect(() => {
    localStorage.setItem(cartKey, JSON.stringify(items));
  }, [cartKey, items]);

  useEffect(() => {
    localStorage.setItem(ordersKey, JSON.stringify(orders));
  }, [ordersKey, orders]);

  const addToCart = useCallback((incoming: Omit<CartItem, 'quantity'>, qty = 1) => {
    setItems((prev) => {
      const idx = prev.findIndex((i) => i.id === incoming.id);
      if (idx >= 0) {
        const next = [...prev];
        next[idx] = { ...next[idx], quantity: next[idx].quantity + qty };
        return next;
      }
      return [...prev, { ...incoming, quantity: Math.max(1, qty) }];
    });
  }, []);

  const updateQuantity = useCallback((id: string, quantity: number) => {
    if (quantity <= 0) {
      setItems((prev) => prev.filter((i) => i.id !== id));
      return;
    }
    setItems((prev) => prev.map((i) => (i.id === id ? { ...i, quantity } : i)));
  }, []);

  const removeFromCart = useCallback((id: string) => {
    setItems((prev) => prev.filter((i) => i.id !== id));
  }, []);

  const clearCart = useCallback(() => {
    setItems([]);
  }, []);

  const updateDeliveryAndPayment = useCallback(
    (delivery: DeliverySettings, payment: PaymentMethod) => {
      const next = { delivery, payment };
      setPrefs(next);
      localStorage.setItem(prefsKey, JSON.stringify(next));
    },
    [prefsKey]
  );

  const subtotal = useMemo(
    () => items.reduce((sum, item) => sum + item.price * item.quantity, 0),
    [items]
  );

  const promoDiscount = useMemo(
    () => (promoCode.trim().toUpperCase() === 'LUMO10' ? Math.round(subtotal * 0.1) : 0),
    [promoCode, subtotal]
  );

  const discount = useMemo(() => {
    const oldPriceDiscount = items.reduce((sum, item) => {
      if (!item.oldPrice || item.oldPrice <= item.price) return sum;
      return sum + (item.oldPrice - item.price) * item.quantity;
    }, 0);

    return oldPriceDiscount + promoDiscount;
  }, [items, promoDiscount]);

  const finalTotal = Math.max(0, subtotal - promoDiscount);
  const totalCount = useMemo(
    () => items.reduce((sum, item) => sum + item.quantity, 0),
    [items]
  );

  const placeOrder = useCallback(
    (input: CheckoutInput): OrderRecord => {
      const orderNum = String(Math.floor(10000 + Math.random() * 90000));
      const now = new Date().toLocaleDateString('uk-UA', {
        day: 'numeric',
        month: 'long',
        year: 'numeric',
      });

      const record: OrderRecord = {
        id: `${Date.now()}`,
        number: orderNum,
        createdAt: now,
        status: 'accepted',
        paymentLabel: PAYMENT_LABELS[input.paymentMethod],
        deliveryLabel: `${DELIVERY_LABELS[input.deliveryMethod]}, ${input.city}`,
        totalAmount: finalTotal,
        itemsCount: totalCount,
        items: items.map((i) => ({
          productId: i.productId,
          name: i.name,
          price: i.price,
          quantity: i.quantity,
          imageUrl: i.imageUrl,
        })),
      };

      setOrders((prev) => [record, ...prev]);
      setItems([]);
      setPromoCode('');
      return record;
    },
    [finalTotal, items, totalCount]
  );

  const cancelOrder = useCallback((orderId: string) => {
    setOrders((prev) =>
      prev.map((order) =>
        order.id === orderId ? { ...order, status: 'cancelled' } : order
      )
    );
  }, []);

  const value = useMemo<CartContextValue>(
    () => ({
      items,
      totalCount,
      subtotal,
      discount,
      finalTotal,
      promoCode,
      setPromoCode,
      addToCart,
      updateQuantity,
      removeFromCart,
      clearCart,
      orders,
      placeOrder,
      cancelOrder,
      deliverySettings: prefs.delivery,
      paymentMethod: prefs.payment,
      updateDeliveryAndPayment,
    }),
    [
      items,
      totalCount,
      subtotal,
      discount,
      finalTotal,
      promoCode,
      addToCart,
      updateQuantity,
      removeFromCart,
      clearCart,
      orders,
      placeOrder,
      cancelOrder,
      prefs.delivery,
      prefs.payment,
      updateDeliveryAndPayment,
    ]
  );

  return <CartContext.Provider value={value}>{children}</CartContext.Provider>;
}

export function CartProvider({ children }: { children: ReactNode }) {
  const { user } = useAuth();
  const scope = getUserScope(user);

  return (
    <ScopedCartProvider key={scope} scope={scope}>
      {children}
    </ScopedCartProvider>
  );
}