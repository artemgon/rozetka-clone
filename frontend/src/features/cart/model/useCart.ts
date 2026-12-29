import { createContext, useContext } from 'react';

export interface CartItem {
  id: string;
  productId: string;
  name: string;
  nameEn?: string;
  price: number;
  oldPrice?: number;
  quantity: number;
  imageUrl: string;
  seller?: string;
  rating?: number;
  badge?: string;
  badgeVariant?: 'sale' | 'hit' | 'new';
  selectedColor?: string;
  selectedStorage?: string;
}

export interface DeliverySettings {
  method:
    | 'lumo_store'
    | 'lumo_pickup'
    | 'lumo_courier'
    | 'lumo_locker'
    | 'np_branch'
    | 'np_locker';
  city: string;
  address: string;
  branch: string;
}

export type PaymentMethod =
  | 'cod'
  | 'pay_now'
  | 'bank_individual'
  | 'bank_business'
  | 'installments';

export type OrderStatus =
  | 'accepted'
  | 'packing'
  | 'shipping'
  | 'delivered'
  | 'cancelled';

export interface OrderRecord {
  id: string;
  number: string;
  createdAt: string;
  status: OrderStatus;
  paymentLabel: string;
  deliveryLabel: string;
  totalAmount: number;
  itemsCount: number;
  items: Array<{
    productId: string;
    name: string;
    price: number;
    quantity: number;
    imageUrl: string;
  }>;
}

export interface CheckoutInput {
  fullName: string;
  phone: string;
  email?: string;
  city: string;
  address: string;
  deliveryMethod: DeliverySettings['method'];
  paymentMethod: PaymentMethod;
  promoCode?: string;
}

export interface CartContextValue {
  items: CartItem[];
  totalCount: number;
  subtotal: number;
  discount: number;
  finalTotal: number;
  promoCode: string;
  setPromoCode: (code: string) => void;
  addToCart: (item: Omit<CartItem, 'quantity'>, qty?: number) => void;
  updateQuantity: (id: string, quantity: number) => void;
  removeFromCart: (id: string) => void;
  clearCart: () => void;
  orders: OrderRecord[];
  placeOrder: (input: CheckoutInput) => OrderRecord;
  cancelOrder: (orderId: string) => void;
  deliverySettings: DeliverySettings;
  paymentMethod: PaymentMethod;
  updateDeliveryAndPayment: (delivery: DeliverySettings, payment: PaymentMethod) => void;
}

export const CartContext = createContext<CartContextValue | null>(null);

export function useCart(): CartContextValue {
  const ctx = useContext(CartContext);
  if (!ctx) {
    throw new Error('useCart must be used inside CartProvider');
  }
  return ctx;
}