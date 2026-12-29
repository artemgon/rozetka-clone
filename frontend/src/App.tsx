import type { ReactNode } from 'react';
import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { AuthProvider } from '@/features/auth/model/AuthContext';
import { useAuth } from '@/features/auth/model/useAuth';
import { StoreLayout } from '@/layouts/StoreLayout/StoreLayout';
import { HomePage } from '@/pages/store/HomePage/HomePage';
import { CatalogPage } from '@/pages/store/CatalogPage/CatalogPage';
import { ProductPage } from '@/pages/store/ProductPage/ProductPage';
import { AuthPage } from '@/pages/store/AuthPage/AuthPage';
import { ProfilePage } from '@/pages/store/ProfilePage/ProfilePage';
import { CartPage } from '@/pages/store/CartPage/CartPage';
import { CheckoutPage } from '@/pages/store/CheckoutPage/CheckoutPage';
import { WishlistProvider } from '@/features/wishlist/model/WishlistContext';
import { CartProvider } from '@/features/cart/model/CartContext';

function RequireAuth({ children }: { children: ReactNode }) {
  const { isAuthenticated } = useAuth();
  if (!isAuthenticated) return <Navigate to="/auth" replace />;
  return children;
}

export default function App() {
  return (
    <AuthProvider>
      <WishlistProvider>
        <CartProvider>
          <BrowserRouter>
            <StoreLayout>
              <Routes>
                <Route path="/" element={<HomePage />} />
                <Route path="/catalog" element={<CatalogPage />} />
                <Route path="/catalog/:categoryId" element={<CatalogPage />} />
                <Route path="/product/:productId" element={<ProductPage />} />
                <Route path="/cart" element={<CartPage />} />
                <Route path="/checkout" element={<CheckoutPage />} />
                <Route path="/auth" element={<AuthPage />} />
                <Route
                  path="/profile"
                  element={
                    <RequireAuth>
                      <ProfilePage />
                    </RequireAuth>
                  }
                />
                <Route path="/wishlist" element={<ProfilePage initialTab="wishlist" />} />
              </Routes>
            </StoreLayout>
          </BrowserRouter>
        </CartProvider>
      </WishlistProvider>
    </AuthProvider>
  );
}