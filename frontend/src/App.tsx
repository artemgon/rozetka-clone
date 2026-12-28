import { BrowserRouter, Route, Routes } from 'react-router-dom';
import { StoreLayout } from '@/layouts/StoreLayout/StoreLayout';
import { HomePage } from '@/pages/store/HomePage/HomePage';
import { CatalogPage } from '@/pages/store/CatalogPage/CatalogPage';
import { ProductPage } from '@/pages/store/ProductPage/ProductPage';

export default function App() {
  return (
    <BrowserRouter>
      <StoreLayout>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/catalog" element={<CatalogPage />} />
          <Route path="/catalog/:categoryId" element={<CatalogPage />} />
          <Route path="/product/:productId" element={<ProductPage />} />
        </Routes>
      </StoreLayout>
    </BrowserRouter>
  );
}