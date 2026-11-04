namespace PortfolioDemo;

public record IncomingMessage(string Channel, string ExternalMessageId, string Text);
public record MessageResult(Guid ConversationId, string Status, string Reply);
public record NewTask(string Title, string Assignee);
public record TaskItem(Guid Id, string Title, string Assignee, string Status, DateTimeOffset CreatedAt);
public record ToolDefinition(string Name, string Description, string[] AllowedAgents);
public record ToolResult(bool Success, string? Data, string? Error);
