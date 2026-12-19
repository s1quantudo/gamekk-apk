using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class Session_ME : ISession
{

    public sealed class __TabState
    {
        public object combatWireLock;
        public int combatSocketGeneration;
        public int combatActorRevision;
        public Session_ME instance;
        public NetworkStream dataStream;
        public BinaryReader dis;
        public BinaryWriter dos;
        public IMessageHandler messageHandler;
        public TcpClient sc;
        public bool connected;
        public bool connecting;
        public Sender sender;
        public Thread initThread;
        public Thread collectorThread;
        public Thread sendThread;
        public int sendByteCount;
        public int recvByteCount;
        public bool getKeyComplete;
        public sbyte[] key;
        public sbyte curR;
        public sbyte curW;
        public int timeConnected;
        public string strRecvByteCount;
        public bool isCancel;
        public bool isRelogin;
        public MyVector recieveMsg;
        public object recieveLock;
        public Queue<Message> recieveQueue;
        public object lockAuto;
        public sbyte serverLogin;
        public bool suppressAutoReconnectOnce;
    }

    private static void _InitTabState(__TabState s)
    {
        s.combatWireLock = new object();
        s.instance = new Session_ME();
        s.sender = new Sender();
        s.key = null;
        s.strRecvByteCount = string.Empty;
        s.recieveMsg = new MyVector();
        s.recieveLock = new object();
        s.recieveQueue = new Queue<Message>();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Session_ME;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Session_ME = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    private static object combatWireLock => _S.combatWireLock;
    private static ref int combatSocketGeneration => ref _S.combatSocketGeneration;
    private static ref int combatActorRevision => ref _S.combatActorRevision;

	internal static int CombatActorRevision => Volatile.Read(ref combatActorRevision);

	internal static void InvalidateCombatSelection()
	{
		lock (combatWireLock)
		{
			Interlocked.Increment(ref combatActorRevision);
			sender.ForgetWrittenSelection();
		}
	}

	public class Sender
	{
		private List<Message> sendingMessage;
		private readonly object queueLock = new object();
		private readonly Dictionary<Message, CombatWork> combatWork = new Dictionary<Message, CombatWork>();
		private readonly AutoResetEvent sendSignal = new AutoResetEvent(false);
		private CombatWork writtenSelection;

		// Called only while combatWireLock is held.
		internal void ForgetWrittenSelection() { writtenSelection = null; }

		internal void SignalSend()
		{
			try
			{
				sendSignal.Set();
			}
			catch (Exception)
			{
			}
		}

		private sealed class CombatWork
		{
			internal readonly int SocketGeneration, ActorRevision, ActorId, SkillId;
			internal readonly Char Actor;
			internal readonly TcpClient Socket;
			internal readonly bool ExplicitSelection;

			internal CombatWork(int socketGeneration, int actorRevision, Char actor, int actorId,
				int skillId, TcpClient socket, bool explicitSelection)
			{
				SocketGeneration = socketGeneration;
				ActorRevision = actorRevision;
				Actor = actor;
				ActorId = actorId;
				SkillId = skillId;
				Socket = socket;
				ExplicitSelection = explicitSelection;
			}

			internal bool MatchesSelection(CombatWork other)
			{
				return other != null && SocketGeneration == other.SocketGeneration &&
					ActorRevision == other.ActorRevision && ReferenceEquals(Actor, other.Actor) &&
					ActorId == other.ActorId && SkillId == other.SkillId && ReferenceEquals(Socket, other.Socket);
			}
		}

		internal bool AddCombatMessage(Message message, int socketGeneration, int actorRevision,
			Char actor, int actorId, int skillId, TcpClient socket, bool explicitSelection)
		{
			lock (queueLock)
			{
				if (!connected || !getKeyComplete || socket == null || !ReferenceEquals(socket, sc) ||
					socketGeneration != Volatile.Read(ref combatSocketGeneration) ||
					actorRevision != CombatActorRevision || actor.charID != actorId)
					return false;
				combatWork.Add(message, new CombatWork(socketGeneration, actorRevision, actor, actorId,
					skillId, socket, explicitSelection));
				sendingMessage.Add(message);
			}
			SignalSend();
			return true;
		}

		private void WriteCombatMessage(Message message, CombatWork work, int workerGeneration)
		{
			lock (combatWireLock)
			{
				if (!connected || !getKeyComplete || work.SocketGeneration != workerGeneration ||
					work.SocketGeneration != Volatile.Read(ref combatSocketGeneration) ||
					work.ActorRevision != CombatActorRevision || !ReferenceEquals(work.Socket, sc) ||
					work.Actor.charID != work.ActorId)
					return;

				if (work.ExplicitSelection)
				{
					// Keep all real selections (shortcuts, skill restoration, Tàn Sát).
					writtenSelection = doSendMessage(message) ? work : null;
					return;
				}

				if (work.SkillId >= 0 && !work.MatchesSelection(writtenSelection))
				{
					// This FIFO entry is one write unit: optional +41 immediately before its +60.
					Message select = new Message((sbyte)41);
					select.writer().writeShort(work.SkillId);
					if (!doSendMessage(select))
					{
						writtenSelection = null;
						return;
					}
					writtenSelection = work;
				}

				if (!doSendMessage(message)) writtenSelection = null;
			}
		}

		public Sender()
		{
			sendingMessage = new List<Message>();
		}

		public void AddMessage(Message message)
		{
			lock (queueLock)
			{
				sendingMessage.Add(message);
			}
			SignalSend();
		}

		public void AddPriorityMessage(Message message)
		{
			lock (queueLock)
			{
				sendingMessage.Insert(0, message);
			}
			SignalSend();
		}

		internal void run(int workerGeneration)
		{
			while (connected && workerGeneration == Volatile.Read(ref combatSocketGeneration))
			{
				try
				{
					if (getKeyComplete)
					{
						while (true)
						{
							Message m = null;
							CombatWork work = null;
							lock (queueLock)
							{
								if (workerGeneration != Volatile.Read(ref combatSocketGeneration)) break;
								if (sendingMessage.Count > 0)
								{
									m = sendingMessage[0];
									sendingMessage.RemoveAt(0);
									if (m != null && combatWork.TryGetValue(m, out work)) combatWork.Remove(m);
								}
							}
							if (m == null)
							{
								break;
							}
							if (work != null) WriteCombatMessage(m, work, workerGeneration);
							else doSendMessage(m);
						}
					}
					if (!connected || workerGeneration != Volatile.Read(ref combatSocketGeneration))
					{
						break;
					}
					try
					{
						// Ngủ hoàn toàn (0% CPU) cho đến khi có gói tin mới, hoàn tất handshake hoặc đóng kết nối.
						sendSignal.WaitOne(250);
					}
					catch (Exception ex)
					{
						Out.LogError(ex.ToString());
					}
				}
				catch (Exception)
				{
				}
			}
		}
	}

	private class MessageCollector
	{
		public void run()
		{
			try
			{
				while (connected)
				{
					Message message = readMessage();
					if (message == null)
					{
						break;
					}
					try
					{
						if (message.command == -27)
						{
							getKey(message);
						}
						else
						{
							onRecieveMsg(message);
						}
					}
					catch (Exception)
					{
					}
				}
			}
			catch (Exception ex3)
			{
				mSystem.println("err run session_me:" + ex3.ToString());
			}
			if (!connected)
			{
				return;
			}
			if (messageHandler != null)
			{
				if (currentTimeMillis() - timeConnected > 500)
				{
					messageHandler.onDisconnected();
				}
				else
				{
					messageHandler.onConnectionFail();
				}
			}
			if (sc != null)
			{
				cleanNetwork();
			}
		}

		private void getKey(Message message)
		{
			try
			{
				sbyte b = message.reader().readSByte();
				Session_ME.key = new sbyte[b];
				for (int i = 0; i < b; i++)
				{
					Session_ME.key[i] = message.reader().readSByte();
				}
				for (int j = 0; j < Session_ME.key.Length - 1; j++)
				{
					sbyte[] key = Session_ME.key;
					int num = j + 1;
					key[num] ^= Session_ME.key[j];
				}
				Message secResp = GameKKSecurity.TryBuildHandshakeResponse(message.reader());
				if (secResp != null)
				{
					sender.AddPriorityMessage(secResp);
				}
				getKeyComplete = true;
				sender?.SignalSend();
			}
			catch (Exception)
			{
			}
		}

			private Message readMessage()
			{
				int num = 200;
				try
				{
					sbyte b = dis.ReadSByte();
					num = b;
					if (getKeyComplete)
					{
						b = readKey(b);
					}
					int num2;
					if (b == -32)
					{
						b = dis.ReadSByte();
						if (getKeyComplete)
						{
							b = readKey(b);
						}
						sbyte b2 = readKey(dis.ReadSByte());
						sbyte b3 = readKey(dis.ReadSByte());
						sbyte b4 = readKey(dis.ReadSByte());
						sbyte b5 = readKey(dis.ReadSByte());
						num2 = ((b2 & 0xFF) << 24) | ((b3 & 0xFF) << 16) | ((b4 & 0xFF) << 8) | (b5 & 0xFF);
					}
					else if (getKeyComplete)
					{
						sbyte b6 = dis.ReadSByte();
						sbyte b7 = dis.ReadSByte();
						num2 = ((readKey(b6) & 0xFF) << 8) | (readKey(b7) & 0xFF);
					}
					else
					{
						sbyte b8 = dis.ReadSByte();
						sbyte b9 = dis.ReadSByte();
						num2 = (b8 & 0xFF00) | (b9 & 0xFF);
					}
					sbyte[] array = new sbyte[num2];
					byte[] src = dis.ReadBytes(num2);
					array = ArrayCast.cast(src);
					recvByteCount += 5 + num2;
					int num5 = recvByteCount + sendByteCount;
					strRecvByteCount = num5 / 1024 + "." + num5 % 1024 / 102 + "Kb";
					if (getKeyComplete)
					{
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = readKey(array[i]);
						}
					}
					return new Message(b, array);
				}
				catch (Exception ex)
				{
					// Khi đổi tab / đóng socket, Unity Windows hay ném IOException/WSACancelBlockingCall.
					// Đây là disconnect bình thường, không log đỏ spam Console.
					if (!connected || ex is IOException || ex is ObjectDisposedException)
					{
						return null;
					}
					Debug.LogError(num + "-----------------:" + ex.ToString());
				}
				return null;
			}
	}
    protected static ref Session_ME instance => ref _S.instance;
    private static ref NetworkStream dataStream => ref _S.dataStream;
    private static ref BinaryReader dis => ref _S.dis;
    private static ref BinaryWriter dos => ref _S.dos;
    public static ref IMessageHandler messageHandler => ref _S.messageHandler;
    private static ref TcpClient sc => ref _S.sc;
    public static ref bool connected => ref _S.connected;
    public static ref bool connecting => ref _S.connecting;
    private static ref Sender sender => ref _S.sender;
    public static ref Thread initThread => ref _S.initThread;
    public static ref Thread collectorThread => ref _S.collectorThread;
    public static ref Thread sendThread => ref _S.sendThread;
    public static ref int sendByteCount => ref _S.sendByteCount;
    public static ref int recvByteCount => ref _S.recvByteCount;
    private static ref bool getKeyComplete => ref _S.getKeyComplete;
    public static ref sbyte[] key => ref _S.key;
    private static ref sbyte curR => ref _S.curR;
    private static ref sbyte curW => ref _S.curW;
    private static ref int timeConnected => ref _S.timeConnected;
    public static ref string strRecvByteCount => ref _S.strRecvByteCount;
    public static ref bool isCancel => ref _S.isCancel;
    public static ref bool isRelogin => ref _S.isRelogin;

	private string host;

	private int port;
    public static ref MyVector recieveMsg => ref _S.recieveMsg;
    private static object recieveLock => _S.recieveLock;
    private static Queue<Message> recieveQueue => _S.recieveQueue;
    private static ref object lockAuto => ref _S.lockAuto;
    public static ref sbyte serverLogin => ref _S.serverLogin;

	public Session_ME()
	{
		Debug.Log("init Session_ME");
		lockAuto = new object();
	}

	public static Session_ME gI()
	{
		return instance;
	}

	public bool isConnected()
	{
		return connected;
	}
    public static ref bool suppressAutoReconnectOnce => ref _S.suppressAutoReconnectOnce;

	public void autoReconnect()
	{
		if (suppressAutoReconnectOnce || !GameScr.ShouldAllowAutoReconnect())
		{
			suppressAutoReconnectOnce = false;
			isRelogin = false;
			if (GameCanvas.currentScreen != GameCanvas.selectsvScr)
			{
				GameCanvas.gI().resetToLoginScr();
			}
			return;
		}
		if (GameCanvas.currentScreen != GameCanvas.selectsvScr)
		{
			GameCanvas.gI().resetToLoginScr();
		}

		if (isRelogin)
		{
			huyLock();
		}
		else
		{
			isRelogin = true;
			global::GameContext.StartThread(new ThreadStart(AutoLogin), isBackground: true);
		}
	}

	public void AutoLogin()
	{
		while (isRelogin && !suppressAutoReconnectOnce && GameScr.ShouldAllowAutoReconnect())
		{
			try
			{
				GameCanvas.startWaitDlgWithoutCancel();
				this.close();
				Thread.Sleep(5000);
				if (!isRelogin || !GameScr.ShouldAllowAutoReconnect())
				{
					isRelogin = false;
					break;
				}
				this.connect(this.host, this.port);
				GameMidlet.serverLogin = serverLogin;
				GameCanvas.startWaitDlg(mResources.LOGGING);
				Service.gI().login(SelectServerScr.uname, SelectServerScr.pass, "2.5.1");
				LockAuto(10000);
				if (!isRelogin || !GameScr.ShouldAllowAutoReconnect())
				{
					isRelogin = false;
					break;
				}
				GameCanvas.startWaitDlg(mResources.LOGGING);
				string nameToSelect = SelectCharScr.nameSelect;
				if (string.IsNullOrEmpty(nameToSelect) && SelectCharScr.gI().name != null && SelectCharScr.gI().name.Length > 0)
				{
					nameToSelect = SelectCharScr.gI().name[0];
				}
				Service.gI().selectCharToPlay(nameToSelect);
				LockAuto(5000);
			}
			catch (Exception var2)
			{
				Debug.LogError("Kết nối lại lỗi " + var2.Message);
			}
		}
		isRelogin = false;
	}

	public static void LockAuto(int mili = 10000)
	{
		lock (lockAuto)
		{
			Monitor.Wait(lockAuto, mili);
		}
	}

	public static void huyLock()
	{
		lock (lockAuto)
		{
			Monitor.PulseAll(lockAuto);
		}
	}

	public void setHandler(IMessageHandler msgHandler)
	{
		messageHandler = msgHandler;
	}

	public void connect(string host, int port)
	{
		if (!GameKKSecurity.ValidateBeforeConnect(host, port))
		{
			if (!GameKKSecurity.IsApkSignatureValid())
			{
				GameCanvas.startOKDlg(GameKKSecurity.GetTamperWarningMessage());
			}
			if (messageHandler != null)
			{
				messageHandler.onConnectionFail();
			}
			return;
		}
		if (!connected && !connecting)
		{
			this.host = host;
			this.port = port;
			getKeyComplete = false;
			initThread = global::GameContext.CreateThread(NetworkInit, isBackground: true);
			initThread.Start();
			serverLogin = GameMidlet.serverLogin;
		}
	}

	private void NetworkInit()
	{
		connecting = true;
		Thread.CurrentThread.Priority = System.Threading.ThreadPriority.Highest;
		connected = true;
		try
		{
			doConnect(host, port);
			messageHandler.onConnectOK();
		}
		catch (OperationCanceledException)
		{
			// A newer generation or an explicit close already owns the lifecycle state.
		}
		catch (Exception ex)
		{
			if (messageHandler != null)
			{
				close();
				Debug.LogError(">>>>>>>>>>>:" + ex.ToString());
				messageHandler.onConnectionFail();
			}
		}
	}

	public void doConnect(string host, int port)
	{
		var socket = new TcpClient();
		int socketGeneration;
		lock (combatWireLock)
		{
			socketGeneration = Interlocked.Increment(ref combatSocketGeneration);
			Interlocked.Increment(ref combatActorRevision);
			sender.ForgetWrittenSelection();
			sc = socket;
		}
		socket.Connect(host, port);
		lock (combatWireLock)
		{
			if (socketGeneration != Volatile.Read(ref combatSocketGeneration) || !ReferenceEquals(socket, sc))
				throw new OperationCanceledException();
			socket.ReceiveBufferSize = 128000;
			dataStream = socket.GetStream();
			dis = new BinaryReader(dataStream, new UTF8Encoding());
			dos = new BinaryWriter(dataStream, new UTF8Encoding());
		}
		global::GameContext.StartThread(() => sender.run(socketGeneration), isBackground: true);
		MessageCollector messageCollector = new MessageCollector();
		collectorThread = global::GameContext.CreateThread(messageCollector.run, isBackground: true);
		collectorThread.Start();
		timeConnected = currentTimeMillis();
		connecting = false;
		doSendMessage(new Message(-27));
	}

	public void sendMessage(Message message)
	{
		sender.AddMessage(message);
	}

	internal bool TryQueueCombatMessage(Message message, Char actor, int actorId, int actorRevision,
		int skillId, bool explicitSelection)
	{
		if (actor == null || message == null) return false;
		int socketGeneration = Volatile.Read(ref combatSocketGeneration);
		TcpClient socket = sc;
		return sender.AddCombatMessage(message, socketGeneration, actorRevision, actor, actorId,
			skillId, socket, explicitSelection);
	}

	private static bool doSendMessage(Message m)
	{
		sbyte[] data = m.getData();
		try
		{
			if (getKeyComplete)
			{
				sbyte value = writeKey(m.command);
				dos.Write(value);
			}
			else
			{
				dos.Write(m.command);
			}
			if (data != null)
			{
				int num = data.Length;
				if (m.command == -31)
				{
					dos.Write((short)num);
				}
				else if (getKeyComplete)
				{
					int num2 = writeKey((sbyte)(num >> 8));
					dos.Write((sbyte)num2);
					int num3 = writeKey((sbyte)(num & 0xFF));
					dos.Write((sbyte)num3);
				}
				else
				{
					dos.Write((ushort)num);
				}
				if (getKeyComplete)
				{
					for (int i = 0; i < data.Length; i++)
					{
						sbyte value2 = writeKey(data[i]);
						dos.Write(value2);
					}
				}
				sendByteCount += 5 + data.Length;
			}
			else
			{
				if (getKeyComplete)
				{
					int num4 = 0;
					int num5 = writeKey((sbyte)(num4 >> 8));
					dos.Write((sbyte)num5);
					int num6 = writeKey((sbyte)(num4 & 0xFF));
					dos.Write((sbyte)num6);
				}
				else
				{
					dos.Write((ushort)0);
				}
				sendByteCount += 5;
			}
			dos.Flush();
			return true;
		}
		catch (Exception ex)
		{
			mSystem.println("err doSendMessage:" + ex.StackTrace);
			return false;
		}
	}

		public static sbyte readKey(sbyte b)
		{
			sbyte[] array = key;
			sbyte num = curR;
			curR = (sbyte)(num + 1);
			sbyte result = (sbyte)((array[num] & 0xFF) ^ (b & 0xFF));
			if (curR >= key.Length)
			{
				curR = (sbyte)(curR % (sbyte)key.Length);
			}
			return result;
		}

		public static sbyte writeKey(sbyte b)
		{
			sbyte[] array = key;
			sbyte num = curW;
			curW = (sbyte)(num + 1);
			sbyte result = (sbyte)((array[num] & 0xFF) ^ (b & 0xFF));
			if (curW >= key.Length)
			{
				curW = (sbyte)(curW % (sbyte)key.Length);
			}
			return result;
		}

	public static void onRecieveMsg(Message msg)
	{
		if (Thread.CurrentThread.Name == Main.mainThreadName)
		{
			messageHandler.onMessage(msg);
		}
		else
		{
			lock (recieveLock)
			{
				recieveQueue.Enqueue(msg);
			}
		}
	}

	public static void update()
	{
		int processed = 0;
		while (true)
		{
			Message message = null;
			int remaining = 0;
			lock (recieveLock)
			{
				if (recieveQueue.Count == 0)
				{
					break;
				}
				message = recieveQueue.Dequeue();
				remaining = recieveQueue.Count;
			}
			if (message != null)
			{
				messageHandler.onMessage(message);
			}
			processed++;
			if (processed >= 120 && remaining < 300)
			{
				break;
			}
		}
	}

	public void close()
	{
		lock (recieveLock)
		{
			recieveQueue.Clear();
		}
		recieveMsg.removeAllElements();
		cleanNetwork();
	}

	private static void cleanNetwork()
	{
		// Interrupt the captured socket before the lock so a pending write cannot block close.
		TcpClient closingSocket = sc;
		try { closingSocket?.Close(); } catch (Exception) { }
		lock (combatWireLock)
		{
			if (!ReferenceEquals(closingSocket, sc)) return;
			Interlocked.Increment(ref combatSocketGeneration);
			Interlocked.Increment(ref combatActorRevision);
			sender.ForgetWrittenSelection();
			CleanNetworkCore();
		}
	}

	private static void CleanNetworkCore()
	{
		key = null;
		curR = 0;
		curW = 0;
		try
		{
			connected = false;
			connecting = false;
			sender?.SignalSend();
			if (sc != null)
			{
				sc.Close();
				sc = null;
			}
			if (dataStream != null)
			{
				dataStream.Close();
				dataStream = null;
			}
			if (dos != null)
			{
				dos.Close();
				dos = null;
			}
			if (dis != null)
			{
				dis.Close();
				dis = null;
			}
			sendThread = null;
			collectorThread = null;
		}
		catch (Exception)
		{
		}
	}

	public static int currentTimeMillis()
	{
		return Environment.TickCount;
	}

	public static byte convertSbyteToByte(sbyte var)
	{
		if (var > 0)
		{
			return (byte)var;
		}
		return (byte)(var + 256);
	}

	public static byte[] convertSbyteToByte(sbyte[] var)
	{
		byte[] array = new byte[var.Length];
		for (int i = 0; i < var.Length; i++)
		{
			if (var[i] > 0)
			{
				array[i] = (byte)var[i];
			}
			else
			{
				array[i] = (byte)(var[i] + 256);
			}
		}
		return array;
	}
}
