import styles from './LinkText.module.css';

const LinkText = ({ children, onClick }) => {
    return (
        <span className={styles.link} onClick={onClick}>
            {children}
        </span>
    );
};

export default LinkText;