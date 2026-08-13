import { useState } from 'react';
import { useFetchOptions, usePrintDispatch } from '../api/client';
import styles from './PrintPage.module.css';

export function PrintPage() {
  const [filePath, setFilePath] = useState('');
  const [queueKey, setQueueKey] = useState('');
  const { data: options, isLoading: optionsLoading } = useFetchOptions();
  const printMutation = usePrintDispatch();

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    printMutation.mutate({ filePath, queueKey });
  };

  return (
    <div>
      <h2>Print</h2>
      <form className={styles.form} onSubmit={handleSubmit}>
        <div className={styles.fieldGroup}>
          <label htmlFor="file-path">File Path</label>
          <input
            id="file-path"
            type="text"
            className={styles.input}
            value={filePath}
            onChange={(e) => setFilePath(e.target.value)}
            data-testid="file-path-input"
            placeholder="/path/to/generated/file.txt"
            required
          />
        </div>

        <div className={styles.fieldGroup}>
          <label htmlFor="queue-select">Queue</label>
          <select
            id="queue-select"
            className={styles.select}
            value={queueKey}
            onChange={(e) => setQueueKey(e.target.value)}
            data-testid="queue-select"
            required
            disabled={optionsLoading}
          >
            <option value="">Select queue...</option>
            {options &&
              Object.entries(options).map(([key, value]) => (
                <option key={key} value={key}>
                  {key} ({value})
                </option>
              ))}
          </select>
        </div>

        <button
          type="submit"
          className={styles.button}
          disabled={printMutation.isPending}
          data-testid="reprint-btn"
        >
          {printMutation.isPending ? 'Dispatching...' : 'Print'}
        </button>

        {printMutation.isError && (
          <div className={styles.error} data-testid="error-message">
            {printMutation.error?.message || 'Print dispatch failed'}
          </div>
        )}

        {printMutation.data?.success && (
          <div className={styles.result} data-testid="reprint-success">
            Print job dispatched successfully.
          </div>
        )}
      </form>
    </div>
  );
}
