CREATE OR ALTER PROCEDURE Book_Insert
    @Title NVARCHAR(200),
    @Author NVARCHAR(200),
    @PublishYear INT,
    @ISBN NVARCHAR(50),
    @ContentsXml XML
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRAN;

        -- Защита от дублей и гонок
        IF EXISTS (SELECT 1 FROM Books WITH (UPDLOCK, HOLDLOCK) WHERE ISBN = @ISBN)
        BEGIN
            RAISERROR ('Book with this ISBN already exists', 16, 1);
            RETURN;
        END

        INSERT INTO Books (Title, Author, PublishYear, ISBN, ContentsXml)
        VALUES (@Title, @Author, @PublishYear, @ISBN, @ContentsXml);

        DECLARE @NewId INT = SCOPE_IDENTITY();

        COMMIT;

        SELECT @NewId AS Id;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        DECLARE @ErrMsg NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @ErrSeverity INT = ERROR_SEVERITY();
        DECLARE @ErrState INT = ERROR_STATE();

        RAISERROR (@ErrMsg, @ErrSeverity, @ErrState);
    END CATCH
END
