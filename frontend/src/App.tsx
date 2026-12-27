import { BrowserRouter, Route, Routes } from 'react-router-dom';
import { StoreLayout } from '@/layouts/StoreLayout/StoreLayout';
import { HomePage } from '@/pages/store/HomePage/HomePage';

export default function App() {
  return (
    <BrowserRouter>
      <StoreLayout>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/catalog" element={<HomePage />} />
          <Route path="/catalog/:categorySlug" element={<HomePage />} />
        </Routes>
      </StoreLayout>
    </BrowserRouter>
  );
}