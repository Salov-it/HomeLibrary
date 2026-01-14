Create PROCEDURE Book_Update
    @Id INT,
    @RowVer BINARY(8),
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

        UPDATE Books
        SET Title = @Title,
            Author = @Author,
            PublishYear = @PublishYear,
            ISBN = @ISBN,
            ContentsXml = @ContentsXml
        WHERE Id = @Id AND RowVer = @RowVer;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR ('Concurrency conflict: record was modified or deleted', 16, 1);
            ROLLBACK;
            RETURN;
        END

        -- Вернуть новый RowVer
        SELECT RowVer FROM Books WHERE Id = @Id;

        COMMIT;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK;

        THROW;
    END CATCH
END
