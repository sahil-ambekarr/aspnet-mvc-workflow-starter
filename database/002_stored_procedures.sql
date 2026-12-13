-- Transactional stored procedures using Table-Valued Parameters (TVP)

CREATE OR ALTER PROCEDURE dbo.usp_CreateWorkflowJob
    @JobId       UNIQUEIDENTIFIER,
    @ExternalRef NVARCHAR(64),
    @PayloadJson NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.WorkflowJobs (JobId, ExternalRef, Status, PayloadJson)
    VALUES (@JobId, @ExternalRef, 'Pending', @PayloadJson);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CompleteWorkflowJobWithItems
    @JobId  UNIQUEIDENTIFIER,
    @Status NVARCHAR(32),
    @Items  dbo.WorkflowJobItemTableType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;
    BEGIN TRY
        UPDATE dbo.WorkflowJobs
        SET Status = @Status,
            UpdatedAtUtc = SYSUTCDATETIME()
        WHERE JobId = @JobId;

        MERGE dbo.WorkflowJobItems AS target
        USING @Items AS source
            ON target.JobId = @JobId AND target.LineKey = source.LineKey
        WHEN MATCHED THEN
            UPDATE SET
                ItemCode = source.ItemCode,
                Description = source.Description,
                Quantity = source.Quantity
        WHEN NOT MATCHED THEN
            INSERT (JobId, LineKey, ItemCode, Description, Quantity)
            VALUES (@JobId, source.LineKey, source.ItemCode, source.Description, source.Quantity);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO
