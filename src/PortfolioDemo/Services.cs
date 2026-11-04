using System.Collections.Concurrent;

namespace PortfolioDemo;

public sealed class DemoConversationService
{
    private readonly ConcurrentDictionary<string, MessageResult> _processed = new();

    public MessageResult Process(IncomingMessage message)
    {
        if (string.IsNullOrWhiteSpace(message.Channel) ||
            string.IsNullOrWhiteSpace(message.ExternalMessageId) ||
            string.IsNullOrWhiteSpace(message.Text))
            throw new ArgumentException("Channel, ExternalMessageId y Text son obligatorios.");

        var key = $"{message.Channel.Trim().ToUpperInvariant()}:{message.ExternalMessageId.Trim()}";
        var created = new MessageResult(Guid.NewGuid(), "ACCEPTED",
            "Mensaje registrado en la demostración. No se invocó ningún modelo de IA.");
        var stored = _processed.GetOrAdd(key, created);
        return ReferenceEquals(stored, created)
            ? stored
            : stored with { Status = "DUPLICATE", Reply = "El mensaje ya había sido registrado." };
    }
}

public sealed class DemoToolRegistry
{
    private static readonly ToolDefinition[] Tools =
    [
        new("shipment_status", "Consulta simulada de seguimiento", ["logistics"]),
        new("stock_summary", "Resumen simulado de inventario", ["logistics", "inventory"]),
        new("sales_summary", "Resumen simulado de ventas", ["sales"])
    ];

    public IReadOnlyList<ToolDefinition> ForAgent(string agent) =>
        Tools.Where(t => t.AllowedAgents.Contains(agent, StringComparer.OrdinalIgnoreCase)).ToArray();

    public ToolResult Execute(string agent, string tool)
    {
        var allowed = ForAgent(agent).Any(t => t.Name.Equals(tool, StringComparison.OrdinalIgnoreCase));
        if (!allowed) return new ToolResult(false, null, "Herramienta no autorizada para este agente.");
        return new ToolResult(true, "{\"sample\":true,\"items\":3}", null);
    }
}

public sealed class DemoTaskService
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();
    public IReadOnlyList<TaskItem> List() => _tasks.Values.OrderByDescending(t => t.CreatedAt).ToArray();
    public TaskItem Create(NewTask task)
    {
        if (string.IsNullOrWhiteSpace(task.Title) || string.IsNullOrWhiteSpace(task.Assignee))
            throw new ArgumentException("Title y Assignee son obligatorios.");
        var item = new TaskItem(Guid.NewGuid(), task.Title.Trim(), task.Assignee.Trim(), "PENDING", DateTimeOffset.UtcNow);
        _tasks[item.Id] = item;
        return item;
    }
}
