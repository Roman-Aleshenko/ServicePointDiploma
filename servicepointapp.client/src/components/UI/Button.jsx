import styles from './Button.module.css';

const Button = ({ children, variant = 'primary', type = 'button', onClick, className, disabled, ...rest }) => {
    const classes = [
        styles.button,
        variant === 'secondary' ? styles.secondary : styles.primary,
        className
    ].filter(Boolean).join(' ');

    return (
        <button
            type={type}
            className={classes}
            onClick={onClick}
            disabled={disabled}
            {...rest}
        >
            {children}
        </button>
    );
};

export default Button;