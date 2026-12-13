-- Initial schema for decoupled workflow jobs and line items

CREATE TABLE dbo.WorkflowJobs (
    JobId           UNIQUEIDENTIFIER NOT NULL PRIMARY KEY DEFAULT NEWID(),
    ExternalRef     NVARCHAR(64)     NOT NULL,
    Status          NVARCHAR(32)     NOT NULL DEFAULT 'Pending',
    PayloadJson     NVARCHAR(MAX)    NULL,
    CreatedAtUtc    DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAtUtc    DATETIME2        NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.WorkflowJobItems (
    ItemId          INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    JobId           UNIQUEIDENTIFIER  NOT NULL,
    LineKey         NVARCHAR(64)      NOT NULL,
    ItemCode        NVARCHAR(64)      NOT NULL,
    Description     NVARCHAR(256)     NOT NULL,
    Quantity        INT               NOT NULL,
    CONSTRAINT FK_WorkflowJobItems_WorkflowJobs
        FOREIGN KEY (JobId) REFERENCES dbo.WorkflowJobs (JobId) ON DELETE CASCADE,
    CONSTRAINT UQ_WorkflowJobItems_JobLine UNIQUE (JobId, LineKey)
);
GO

CREATE NONCLUSTERED INDEX IX_WorkflowJobItems_JobId_Covering
    ON dbo.WorkflowJobItems (JobId)
    INCLUDE (LineKey, ItemCode, Description, Quantity);
GO

CREATE TYPE dbo.WorkflowJobItemTableType AS TABLE (
    LineKey     NVARCHAR(64)  NOT NULL,
    ItemCode    NVARCHAR(64)  NOT NULL,
    Description NVARCHAR(256) NOT NULL,
    Quantity    INT           NOT NULL
);
GO
