import { useState, useEffect, useRef, useCallback } from 'react';
import { useSearchParams } from 'react-router-dom';
import * as signalR from '@microsoft/signalr';
import { MessageCircle, Send, ArrowLeft } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import Header from '../components/Header/Header';
import Sidebar from '../components/Sidebar/Sidebar';
import api from '../services/api';
import styles from './ChatPage.module.css';

const ChatPage = () => {
  const { user } = useAuth();
  const [searchParams] = useSearchParams();

  const [sidebarOpen, setSidebarOpen] = useState(false);
  const [conversations, setConversations] = useState([]);  // список диалогов
  const [messages, setMessages] = useState([]);            // сообщения активного диалога
  const [activeConv, setActiveConv] = useState(null);      // выбранный диалог
  const [inputText, setInputText] = useState('');
  const [loadingConvs, setLoadingConvs] = useState(true);
  const [loadingMsgs, setLoadingMsgs] = useState(false);
  const [autoOpenDone, setAutoOpenDone] = useState(false); // флаг: auto-open из URL уже выполнен

  // Ref на SignalR соединение — не вызывает ре-рендер при изменении
  const hubRef = useRef(null);
  // Ref на невидимый div в конце списка сообщений — для автопрокрутки
  const messagesEndRef = useRef(null);
  // Ref на текущий диалог — нужен внутри SignalR-обработчика (closure не видит state)
  const activeConvRef = useRef(null);
  // Счётчик загрузок — предотвращает race condition при быстром переключении диалогов
  const loadIdRef = useRef(0);
  const currentUserId = user?.id;

  useEffect(() => { activeConvRef.current = activeConv; }, [activeConv]);

  // Устанавливаем SignalR-соединение при монтировании компонента
  useEffect(() => {
    const token = localStorage.getItem('accessToken');
    const hub = new signalR.HubConnectionBuilder()
      .withUrl('/chatHub', { accessTokenFactory: () => token })
      .withAutomaticReconnect()    // при обрыве — автоматически переподключается
      .build();

    // Обработчик входящих сообщений (как от нас самих — echo, так и от собеседника)
    hub.on('ReceiveMessage', (msg) => {
      const conv = activeConvRef.current;

      // Определяем, с кем связано это сообщение (другой участник переписки)
      // Используем == (не ===): SignalR может вернуть number, AuthContext — string
      // eslint-disable-next-line eqeqeq
      const msgOtherUserId = msg.senderUserId == currentUserId ? msg.receiverUserId : msg.senderUserId;

      // Добавляем сообщение только если оно относится к открытому диалогу
      // eslint-disable-next-line eqeqeq
      if (conv && msgOtherUserId == conv.otherUserId) {
        setMessages(prev => {
          // Дедупликация: SignalR может доставить сообщение дважды (echo + получатель)
          if (prev.some(m => m.id === msg.id)) return prev;
          return [...prev, msg];
        });
      }

      // Обновляем список диалогов (lastMessage, lastMessageAt) при любом входящем сообщении
      api.get('/chat/conversations').then(r => {
        const seen = new Set();
        const unique = r.data.filter(c => {
          if (seen.has(c.key)) return false;
          seen.add(c.key);
          return true;
        });
        setConversations(unique);
      }).catch(() => {});
    });

    hub.start().catch(console.error);
    hubRef.current = hub;

    // При размонтировании — закрываем WebSocket соединение
    return () => { hub.stop(); };
  }, [currentUserId]);

  const loadConversations = useCallback(async () => {
    try {
      const res = await api.get('/chat/conversations');
      setConversations(res.data);
    } catch { /* ignore */ }
  }, []);

  useEffect(() => {
    setLoadingConvs(true);
    loadConversations().finally(() => setLoadingConvs(false));
  }, [loadConversations]);

  // Select conversation by otherUserId
  const openConvForUser = useCallback(async (otherUserId, otherUserName) => {
    const myLoadId = ++loadIdRef.current;
    const conv = { key: `pair-${Math.min(currentUserId, otherUserId)}-${Math.max(currentUserId, otherUserId)}`, otherUserId, otherUserName };
    setActiveConv(conv);
    setLoadingMsgs(true);
    setMessages([]);
    try {
      const res = await api.get(`/chat/with/${otherUserId}`);
      if (loadIdRef.current !== myLoadId) return;
      setMessages(res.data.map(m => ({
        id: m.id,
        senderUserId: m.senderId,
        senderName: m.senderName,
        receiverUserId: m.receiverId,
        text: m.text,
        sentAt: m.sentAt,
      })));
    } catch {
      if (loadIdRef.current === myLoadId) setMessages([]);
    }
    finally {
      if (loadIdRef.current === myLoadId) setLoadingMsgs(false);
    }
  }, [currentUserId]);

  // Auto-open from URL params (orderId or userId) — run once after convs load
  useEffect(() => {
    if (autoOpenDone || loadingConvs) return;

    const orderIdParam = searchParams.get('orderId');
    const userIdParam  = searchParams.get('userId');
    const userNameParam = searchParams.get('userName') || 'Пользователь';

    if (orderIdParam) {
      (async () => {
        try {
          const res = await api.get(`/chat/${parseInt(orderIdParam)}`);
          const msgs = res.data;
          if (msgs.length > 0) {
            const first = msgs[0];
            const otherId = first.senderId === currentUserId ? first.receiverId : first.senderId;
            // Prefer name from already-loaded conversations list, then from DTO, then URL param
            const existing = conversations.find(c => c.otherUserId === otherId);
            const nameFromMsg = first.senderId === currentUserId ? first.receiverName : first.senderName;
            const otherName = existing?.otherUserName ?? nameFromMsg ?? userNameParam;
            openConvForUser(otherId, otherName);
          }
        } catch { /* ignore */ }
      })();
      setAutoOpenDone(true);
    } else if (userIdParam) {
      const uid = parseInt(userIdParam);
      const existing = conversations.find(c => c.otherUserId === uid);
      openConvForUser(uid, existing?.otherUserName ?? userNameParam);
      setAutoOpenDone(true);
    }
  }, [loadingConvs, autoOpenDone, searchParams, conversations, currentUserId, openConvForUser]);

  const selectConversation = (conv) => {
    openConvForUser(conv.otherUserId, conv.otherUserName);
  };

  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  }, [messages]);

  const sendMessage = async () => {
    if (!inputText.trim() || !activeConv || !hubRef.current) return;
    const text = inputText.trim();
    setInputText(''); // очищаем поле сразу (оптимистичное обновление)
    try {
      // Вызываем метод хаба — сервер сохранит и доставит обратно через ReceiveMessage
      await hubRef.current.invoke('SendDirectMessage', activeConv.otherUserId, text);
    } catch {
      // При ошибке возвращаем текст в поле
      setInputText(text);
    }
  };

  const formatTime = (iso) => {
    const d = new Date(iso);
    return d.toLocaleTimeString('ru-RU', { hour: '2-digit', minute: '2-digit' });
  };

  const formatDate = (iso) => {
    const d = new Date(iso);
    const today = new Date();
    if (d.toDateString() === today.toDateString()) return 'Сегодня';
    return d.toLocaleDateString('ru-RU', { day: 'numeric', month: 'short' });
  };

  return (
    <div className={styles.page}>
      <Header onMenuToggle={() => setSidebarOpen(v => !v)} />
      <Sidebar open={sidebarOpen} onClose={() => setSidebarOpen(false)} />

      <main className={styles.main}>
        <div className={styles.chatLayout}>

          {/* Conversations panel */}
          <div className={`${styles.convPanel} ${activeConv ? styles.convPanelHidden : ''}`}>
            <div className={styles.convHeader}>
              <MessageCircle size={18} strokeWidth={1.8} />
              <span>Сообщения</span>
            </div>
            {loadingConvs ? (
              <div className={styles.convLoading}>Загрузка...</div>
            ) : conversations.length === 0 ? (
              <div className={styles.convEmpty}>Нет сообщений</div>
            ) : (
              <ul className={styles.convList}>
                {conversations.map(conv => (
                  <li
                    key={conv.key}
                    className={`${styles.convItem} ${activeConv?.key === conv.key ? styles.convItemActive : ''}`}
                    onClick={() => selectConversation(conv)}
                  >
                    <div className={styles.convAvatar}>
                      {conv.otherUserName.charAt(0).toUpperCase()}
                    </div>
                    <div className={styles.convInfo}>
                      <div className={styles.convName}>{conv.otherUserName}</div>
                      <div className={styles.convLastMsg}>{conv.lastMessage}</div>
                    </div>
                    <div className={styles.convTime}>{formatDate(conv.lastMessageAt)}</div>
                  </li>
                ))}
              </ul>
            )}
          </div>

          {/* Messages panel */}
          <div className={`${styles.msgPanel} ${!activeConv ? styles.msgPanelHidden : ''}`}>
            {!activeConv ? (
              <div className={styles.msgEmpty}>
                <MessageCircle size={48} strokeWidth={1} className={styles.msgEmptyIcon} />
                <p>Выберите диалог</p>
              </div>
            ) : (
              <>
                <div className={styles.msgHeader}>
                  <button className={styles.backBtn} onClick={() => setActiveConv(null)}>
                    <ArrowLeft size={18} />
                  </button>
                  <div className={styles.msgHeaderAvatar}>
                    {activeConv.otherUserName.charAt(0).toUpperCase()}
                  </div>
                  <div className={styles.msgHeaderInfo}>
                    <div className={styles.msgHeaderName}>{activeConv.otherUserName}</div>
                  </div>
                </div>

                <div className={styles.msgList}>
                  {loadingMsgs ? (
                    <div className={styles.msgLoading}>Загрузка...</div>
                  ) : messages.length === 0 ? (
                    <div className={styles.msgNoMessages}>Нет сообщений. Напишите первым!</div>
                  ) : (
                    messages.map((msg, i) => {
                      const isMe = msg.senderUserId === currentUserId;
                      return (
                        <div key={msg.id ?? i} className={`${styles.msgBubbleWrap} ${isMe ? styles.msgBubbleWrapMe : ''}`}>
                          {!isMe && (
                            <div className={styles.msgSenderName}>{msg.senderName}</div>
                          )}
                          <div className={`${styles.msgBubble} ${isMe ? styles.msgBubbleMe : styles.msgBubbleThem}`}>
                            <span className={styles.msgText}>{msg.text}</span>
                            <span className={styles.msgTime}>{formatTime(msg.sentAt)}</span>
                          </div>
                        </div>
                      );
                    })
                  )}
                  <div ref={messagesEndRef} />
                </div>

                <div className={styles.inputBar}>
                  <input
                    className={styles.inputField}
                    type="text"
                    placeholder="Написать сообщение..."
                    value={inputText}
                    onChange={e => setInputText(e.target.value)}
                    onKeyDown={e => e.key === 'Enter' && sendMessage()}
                  />
                  <button className={styles.sendBtn} onClick={sendMessage} disabled={!inputText.trim()}>
                    <Send size={18} />
                  </button>
                </div>
              </>
            )}
          </div>
        </div>
      </main>
    </div>
  );
};

export default ChatPage;
