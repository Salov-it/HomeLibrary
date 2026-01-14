CREATE OR ALTER PROCEDURE Book_SearchByChapter
    @query NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @query IS NULL OR LEN(LTRIM(RTRIM(@query))) = 0
            RAISERROR('Search query cannot be empty',16,1);

        DECLARE @q NVARCHAR(200) = LOWER(LTRIM(RTRIM(@query)));

        DECLARE @words TABLE(word NVARCHAR(100));

        INSERT INTO @words(word)
        SELECT value
        FROM STRING_SPLIT(@q, ' ')
        WHERE LEN(value) > 1;

        IF NOT EXISTS (SELECT 1 FROM @words)
            RAISERROR('Search query is too short',16,1);

        ;WITH Hits AS
        (
            SELECT b.Id
            FROM Books b
            CROSS APPLY b.ContentsXml.nodes('/contents/chapter') AS X(C)
            JOIN @words w
              ON LOWER(X.C.value('@title','nvarchar(200)')) LIKE '%' + w.word + '%'
        )
        SELECT b.*
        FROM Books b
        JOIN (SELECT DISTINCT Id FROM Hits) h ON h.Id = b.Id;

    END TRY
    BEGIN CATCH
        DECLARE @msg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@msg,16,1);
    END CATCH
END
