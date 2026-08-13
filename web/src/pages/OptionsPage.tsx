import { useFetchOptions } from '../api/client';
import styles from './OptionsPage.module.css';

export function OptionsPage() {
  const { data: options, isLoading, error } = useFetchOptions();

  return (
    <div>
      <h2>Printer Queues</h2>
      {isLoading && <p>Loading options...</p>}
      {error && <p data-testid="error-message">Failed to load options.</p>}
      {options && (
        <ul className={styles.list}>
          {Object.entries(options).map(([key, value]) => (
            <li key={key} className={styles.item} data-testid="queue-item">
              <span className={styles.key}>{key}</span>:{' '}
              <span className={styles.value}>{value}</span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
