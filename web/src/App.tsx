import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { Layout } from './Layout';
import { GenerateInvoicePage } from './pages/GenerateInvoicePage';
import { RecordReprintPage } from './pages/RecordReprintPage';
import { OptionsPage } from './pages/OptionsPage';

const queryClient = new QueryClient();

function App() {
  return (
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        <Routes>
          <Route path="/" element={<Layout />}>
            <Route index element={<Navigate to="/generate/invoice" replace />} />
            <Route path="generate" element={<Navigate to="/generate/invoice" replace />} />
            <Route path="generate/invoice" element={<GenerateInvoicePage />} />
            <Route path="reprint" element={<RecordReprintPage />} />
            <Route path="options" element={<OptionsPage />} />
          </Route>
        </Routes>
      </BrowserRouter>
    </QueryClientProvider>
  );
}

export default App;
