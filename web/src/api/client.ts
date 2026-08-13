import axios from 'axios';
import { useMutation, useQuery } from '@tanstack/react-query';

export const apiClient = axios.create({
  baseURL: '',
  headers: {
    'Content-Type': 'application/json',
  },
});

export interface GenerationRequest {
  countryCode: string;
  records: InvoiceRecord[];
}

export interface InvoiceRecord {
  produktName: string;
  ilosc: number;
  cenaJednostka: number;
  cenaBrutto: number;
  name: string;
  surname: string;
  street: string;
  zip: string;
  city: string;
  country: string;
}

export interface GenerationResult {
  success: boolean;
  outputFilePath?: string;
  outputBytes?: string;
  recordCount: number;
  totalAmount: number;
  errorMessage?: string;
}

export interface PrintRequest {
  filePath: string;
  queueKey: string;
}

export interface PrintResult {
  success: boolean;
  errorMessage?: string;
}

export function useGenerateInvoice() {
  return useMutation<GenerationResult, Error, GenerationRequest>({
    mutationFn: (request) => apiClient.post('/api/generate/invoice', request).then((res) => res.data),
  });
}

export function usePrintDispatch() {
  return useMutation<PrintResult, Error, PrintRequest>({
    mutationFn: (request) => apiClient.post('/api/print', request).then((res) => res.data),
  });
}

export function useFetchOptions() {
  return useQuery<Record<string, string>, Error>({
    queryKey: ['options'],
    queryFn: () => apiClient.get('/api/options').then((res) => res.data),
  });
}
