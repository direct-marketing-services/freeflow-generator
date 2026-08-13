import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useGenerateInvoice, type InvoiceRecord } from '../api/client';
import styles from './GenerateInvoicePage.module.css';

const emptyRecord: InvoiceRecord = {
  produktName: '',
  ilosc: 1,
  cenaJednostka: 0,
  cenaBrutto: 0,
  name: '',
  surname: '',
  street: '',
  zip: '',
  city: '',
  country: 'Hungary',
};

export function GenerateInvoicePage() {
  const navigate = useNavigate();
  const [countryCode, setCountryCode] = useState('HU');
  const [records, setRecords] = useState<InvoiceRecord[]>([{ ...emptyRecord }]);
  const generateMutation = useGenerateInvoice();

  const addRecord = () => setRecords((prev) => [...prev, { ...emptyRecord }]);

  const removeRecord = (index: number) => {
    setRecords((prev) => prev.filter((_, i) => i !== index));
  };

  const updateRecord = (index: number, field: keyof InvoiceRecord, value: string | number) => {
    setRecords((prev) =>
      prev.map((record, i) => (i === index ? { ...record, [field]: value } : record))
    );
  };

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    generateMutation.mutate({ countryCode, records });
  };

  return (
    <div>
      <h2>Generate Invoice</h2>
      <form id="generate-invoice-form" className={styles.form} onSubmit={handleSubmit}>
        <div className={styles.fieldGroup}>
          <label htmlFor="country-select">Country</label>
          <select
            id="country-select"
            className={styles.select}
            value={countryCode}
            onChange={(e) => setCountryCode(e.target.value)}
          >
            <option value="HU">Hungary</option>
            <option value="SE" disabled>
              Sweden (Coming soon)
            </option>
          </select>
        </div>

        {records.map((record, index) => (
          <div key={index} className={styles.recordCard}>
            <div className={styles.recordHeader}>
              <h3 className={styles.recordTitle}>Record {index + 1}</h3>
              {records.length > 1 && (
                <button
                  type="button"
                  className={styles.dangerButton}
                  onClick={() => removeRecord(index)}
                  data-testid={`remove-record-${index}`}
                >
                  Remove
                </button>
              )}
            </div>

            <div className={styles.fieldGroup}>
              <label>Produkt Name</label>
              <input
                type="text"
                className={styles.input}
                value={record.produktName}
                onChange={(e) => updateRecord(index, 'produktName', e.target.value)}
                data-testid={`record-${index}-produkt-name`}
                required
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Ilosc</label>
              <input
                type="number"
                min="1"
                className={styles.input}
                value={record.ilosc}
                onChange={(e) => updateRecord(index, 'ilosc', Number(e.target.value))}
                data-testid={`record-${index}-ilosc`}
                required
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Cena Jednostka</label>
              <input
                type="number"
                step="0.01"
                min="0"
                className={styles.input}
                value={record.cenaJednostka}
                onChange={(e) => updateRecord(index, 'cenaJednostka', Number(e.target.value))}
                data-testid={`record-${index}-cena-jednostka`}
                required
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Cena Brutto</label>
              <input
                type="number"
                step="0.01"
                min="0"
                className={styles.input}
                value={record.cenaBrutto}
                onChange={(e) => updateRecord(index, 'cenaBrutto', Number(e.target.value))}
                data-testid={`record-${index}-cena-brutto`}
                required
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Name</label>
              <input
                type="text"
                className={styles.input}
                value={record.name}
                onChange={(e) => updateRecord(index, 'name', e.target.value)}
                data-testid={`record-${index}-name`}
                required
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Surname</label>
              <input
                type="text"
                className={styles.input}
                value={record.surname}
                onChange={(e) => updateRecord(index, 'surname', e.target.value)}
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Street</label>
              <input
                type="text"
                className={styles.input}
                value={record.street}
                onChange={(e) => updateRecord(index, 'street', e.target.value)}
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Zip</label>
              <input
                type="text"
                className={styles.input}
                value={record.zip}
                onChange={(e) => updateRecord(index, 'zip', e.target.value)}
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>City</label>
              <input
                type="text"
                className={styles.input}
                value={record.city}
                onChange={(e) => updateRecord(index, 'city', e.target.value)}
              />
            </div>

            <div className={styles.fieldGroup}>
              <label>Country</label>
              <input
                type="text"
                className={styles.input}
                value={record.country}
                onChange={(e) => updateRecord(index, 'country', e.target.value)}
              />
            </div>
          </div>
        ))}

        <div className={styles.buttonGroup}>
          <button
            type="button"
            className={styles.secondaryButton}
            onClick={addRecord}
            data-testid="add-record"
          >
            Add Record
          </button>
          <button
            type="submit"
            className={styles.button}
            disabled={generateMutation.isPending}
            data-testid="generate-btn"
          >
            {generateMutation.isPending ? 'Generating...' : 'Generate'}
          </button>
        </div>

        {generateMutation.isError && (
          <div className={styles.error} data-testid="error-message">
            {generateMutation.error?.message || 'Generation failed'}
          </div>
        )}

        {generateMutation.data?.success && (
          <div className={styles.result} data-testid="result-summary">
            <p>Generated {generateMutation.data.recordCount} records</p>
            <p>Total amount: {generateMutation.data.totalAmount.toFixed(2)}</p>
            <button
              type="button"
              className={styles.button}
              onClick={() => navigate('/print')}
            >
              Print
            </button>
          </div>
        )}
      </form>
    </div>
  );
}
