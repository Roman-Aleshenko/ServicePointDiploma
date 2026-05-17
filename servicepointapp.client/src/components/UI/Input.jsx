import styles from './Input.module.css';

const Input = ({ label, id, type = 'text', value, onChange, error, placeholder, required, ...rest }) => {
    return (
        <div className={styles.field}>
            {label && (
                <label htmlFor={id} className={styles.label}>
                    {label}
                    {required && <span className={styles.required}>*</span>}
                </label>
            )}
            <input
                id={id}
                type={type}
                value={value}
                onChange={onChange}
                placeholder={placeholder}
                className={`${styles.input} ${error ? styles.inputError : ''}`}
                required={required}
                {...rest}
            />
            {error && <span className={styles.errorText}>{error}</span>}
        </div>
    );
};

export default Input;