namespace NexDesk.Contracts.Constants;

/// <summary>
/// Defines all permission constants used throughout the system.
/// Format: {module}.{action}
/// </summary>
public static class Permissions
{
    public static class Users
    {
        public const string Read = "users.read";
        public const string Create = "users.create";
        public const string Update = "users.update";
        public const string Delete = "users.delete";
    }

    public static class Roles
    {
        public const string Read = "roles.read";
        public const string Create = "roles.create";
        public const string Update = "roles.update";
        public const string Delete = "roles.delete";
    }

    public static class Tickets
    {
        public const string Read = "tickets.read";
        public const string Create = "tickets.create";
        public const string Update = "tickets.update";
        public const string Delete = "tickets.delete";
        public const string Assign = "tickets.assign";
        public const string Resolve = "tickets.resolve";
        public const string Close = "tickets.close";
    }

    public static class KnowledgeBase
    {
        public const string Read = "knowledge.read";
        public const string Create = "knowledge.create";
        public const string Update = "knowledge.update";
        public const string Publish = "knowledge.publish";
    }

    public static class Assets
    {
        public const string Read = "assets.read";
        public const string Create = "assets.create";
        public const string Update = "assets.update";
        public const string Delete = "assets.delete";
    }

    public static class Projects
    {
        public const string Read = "projects.read";
        public const string Create = "projects.create";
        public const string Update = "projects.update";
        public const string Delete = "projects.delete";
    }

    public static class Invoices
    {
        public const string Read = "invoices.read";
        public const string Create = "invoices.create";
        public const string Update = "invoices.update";
        public const string Delete = "invoices.delete";
        public const string Approve = "invoices.approve";
    }

    public static class Reports
    {
        public const string Read = "reports.read";
        public const string Export = "reports.export";
    }

    public static class Settings
    {
        public const string Read = "settings.read";
        public const string Update = "settings.update";
    }
}
