import { useState, useEffect, useRef } from 'react';
import api from '../../services/api';
import Button from '../UI/Button';
import styles from './ScheduleManager.module.css';

const DAYS = ['Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб', 'Вс'];

const ScheduleManager = ({ businessId }) => {
  const [employees, setEmployees] = useState([]);
  const [selectedEmp, setSelectedEmp] = useState('');
  const [schedule, setSchedule] = useState([]);
  const [editDay, setEditDay] = useState(null);
  const [start, setStart] = useState('09:00');
  const [end, setEnd] = useState('18:00');
  const [loading, setLoading] = useState(false);
  const [saveError, setSaveError] = useState('');
  const [dropdownOpen, setDropdownOpen] = useState(false);
  const dropdownRef = useRef(null);

  const fetchEmployees = async () => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers`);
      setEmployees(data);
    } catch {
      // ignore
    }
  };

  const fetchSchedule = async (empId) => {
    try {
      const { data } = await api.get(`/business/${businessId}/performers/${empId}/schedule`);
      setSchedule(data);
    } catch { setSchedule([]); }
  };

  useEffect(() => {
    const handleOutsideClick = (e) => {
      if (dropdownRef.current && !dropdownRef.current.contains(e.target)) {
        setDropdownOpen(false);
      }
    };
    document.addEventListener('mousedown', handleOutsideClick);
    return () => document.removeEventListener('mousedown', handleOutsideClick);
  }, []);

  useEffect(() => { fetchEmployees(); }, [businessId]);
  useEffect(() => {
    if (selectedEmp) fetchSchedule(selectedEmp);
    else setSchedule([]);
  }, [selectedEmp]);

  const saveDay = async () => {
    if (!selectedEmp || editDay === null) return;
    setLoading(true);
    setSaveError('');
    try {
      await api.put(`/business/${businessId}/performers/${selectedEmp}/schedule`, {
        dayOfWeek: toCs(editDay), startTime: start, endTime: end,
      });
      fetchSchedule(selectedEmp);
      setEditDay(null);
    } catch (err) {
      setSaveError(err.response?.data?.message || 'Ошибка сохранения');
    } finally { setLoading(false); }
  };

  const deleteDay = async (scheduleId) => {
    if (!confirm('Удалить этот день?')) return;
    await api.delete(`/business/${businessId}/performers/${selectedEmp}/schedule/${scheduleId}`);
    fetchSchedule(selectedEmp);
  };

  // Frontend: 0=Пн..6=Вс, C# DayOfWeek: 0=Вс,1=Пн..6=Сб → (idx+1)%7
  const toCs = (idx) => (idx + 1) % 7;
  const getScheduleForDay = (dayIndex) => schedule.find(s => s.dayOfWeek === toCs(dayIndex));

  return (
    <div className={styles.card}>
      <h2 className={styles.cardTitle}>График работы</h2>
      <div className={styles.dropdownWrapper} ref={dropdownRef}>
        <button
          type="button"
          className={styles.dropdownTrigger}
          onClick={() => setDropdownOpen(o => !o)}
        >
          <span className={styles.dropdownValue}>
            {selectedEmp
              ? (employees.find(e => String(e.id) === String(selectedEmp))?.name || `Мастер ${selectedEmp}`)
              : 'Выберите сотрудника'}
          </span>
          <span className={`${styles.dropdownArrow} ${dropdownOpen ? styles.dropdownArrowOpen : ''}`}>▾</span>
        </button>
        {dropdownOpen && (
          <ul className={styles.dropdownList}>
            <li
              className={`${styles.dropdownItem} ${!selectedEmp ? styles.dropdownItemActive : ''}`}
              onClick={() => { setSelectedEmp(''); setDropdownOpen(false); }}
            >
              <span className={styles.dropdownItemDot} />
              Выберите сотрудника
            </li>
            {employees.map(emp => (
              <li
                key={emp.id}
                className={`${styles.dropdownItem} ${String(selectedEmp) === String(emp.id) ? styles.dropdownItemActive : ''}`}
                onClick={() => { setSelectedEmp(emp.id); setDropdownOpen(false); }}
              >
                <span className={styles.dropdownItemAvatar}>{(emp.name || 'М').charAt(0).toUpperCase()}</span>
                {emp.name || `Мастер ${emp.id}`}
              </li>
            ))}
          </ul>
        )}
      </div>

      {selectedEmp && (
        <div className={styles.scheduleGrid}>
          {DAYS.map((day, idx) => {
            const daySchedule = getScheduleForDay(idx);
            return (
              <div
                key={idx}
                className={`${styles.scheduleCard} ${daySchedule ? styles.scheduleCardActive : ''}`}
              >
                <strong className={styles.dayName}>{day}</strong>
                {daySchedule ? (
                  <div className={styles.timeSlot}>
                    <span>{daySchedule.startTime?.substring(0, 5)}</span>
                    <span>{daySchedule.endTime?.substring(0, 5)}</span>
                    <button className={styles.deleteBtn} onClick={() => deleteDay(daySchedule.id)}>✕</button>
                  </div>
                ) : (
                  <span className={styles.dayOff}>Выходной</span>
                )}
                <button
                  className={styles.editBtn}
                  onClick={() => { setEditDay(idx); setStart('09:00'); setEnd('18:00'); }}
                >
                  +
                </button>
              </div>
            );
          })}
        </div>
      )}

      {editDay !== null && (
        <div className={styles.editForm}>
          <h3>Редактирование: {DAYS[editDay]}</h3>
          <div className={styles.timeInputs}>
            <div>
              <span className={styles.timeLabel}>Начало</span>
              <input type="time" value={start} onChange={e => setStart(e.target.value)} />
            </div>
            <div>
              <span className={styles.timeLabel}>Конец</span>
              <input type="time" value={end} onChange={e => setEnd(e.target.value)} />
            </div>
          </div>
          {saveError && <div className={styles.error}>{saveError}</div>}
          <div className={styles.editFormButtons}>
            <Button onClick={saveDay} disabled={loading}>Сохранить</Button>
            <Button variant="secondary" onClick={() => setEditDay(null)}>Отмена</Button>
          </div>
        </div>
      )}
    </div>
  );
};

export default ScheduleManager;
