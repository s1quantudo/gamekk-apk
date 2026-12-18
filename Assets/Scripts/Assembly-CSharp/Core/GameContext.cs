using System;
using System.Threading;

/// <summary>
/// Per-tab execution context for GameKK X6 (replaces the 5 copy-pasted W1..W5 namespaces).
/// Uses a [ThreadStatic] ambient pointer so each tab's main-thread tick and background threads
/// (Session_ME socket threads, Auto/TanSat threads, ThreadPool jobs) stay strictly bound
/// to the exact tab that created them — even after the user switches to another visible tab.
/// </summary>
public sealed partial class GameContext
{
    public const int MAX_TABS = 9;

    public readonly int TabId; // 0 = Tab 1 (Root), 1..8 = Tab 2..9
    public readonly string RmsPrefix;

    public bool IsRootTab => TabId == 0;

    public static readonly GameContext Root = new GameContext(0);

    [ThreadStatic]
    private static GameContext _current;

    public static GameContext Current => _current ?? Root;

    public GameContext(int tabId)
    {
        TabId = tabId;
        RmsPrefix = (tabId <= 0) ? string.Empty : ("x6_t" + (tabId + 1) + "_");
    }

    public readonly struct Scope : IDisposable
    {
        private readonly GameContext _previous;

        public Scope(GameContext target)
        {
            _previous = _current;
            _current = target ?? Root;
        }

        public void Dispose()
        {
            _current = _previous;
        }
    }

    public static Scope Enter(GameContext ctx)
    {
        return new Scope(ctx);
    }

    public static void BindThread(GameContext ctx)
    {
        _current = ctx;
    }

    /// <summary>
    /// Creates a Thread permanently bound to the caller's GameContext.
    /// </summary>
    public static Thread CreateThread(ThreadStart action, bool isBackground = false)
    {
        GameContext owner = Current;
        Thread t = new Thread(() =>
        {
            BindThread(owner);
            try
            {
                action();
            }
            finally
            {
                BindThread(null);
            }
        });
        if (isBackground)
        {
            t.IsBackground = true;
        }
        return t;
    }

    /// <summary>
    /// Creates and immediately starts a Thread bound to the caller's GameContext.
    /// </summary>
    public static Thread StartThread(ThreadStart action, bool isBackground = false)
    {
        Thread t = CreateThread(action, isBackground);
        t.Start();
        return t;
    }

    /// <summary>
    /// Queues a ThreadPool work item bound to the caller's GameContext.
    /// </summary>
    public static void QueueWorkItem(Action action)
    {
        GameContext owner = Current;
        ThreadPool.QueueUserWorkItem(_ =>
        {
            BindThread(owner);
            try
            {
                action();
            }
            finally
            {
                BindThread(null);
            }
        });
    }
}
