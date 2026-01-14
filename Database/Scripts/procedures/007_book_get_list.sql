CREATE PROCEDURE Book_GetList
AS
BEGIN
    SELECT Id, Title, Author, PublishYear, ISBN, CreatedAt
    FROM Books
    ORDER BY CreatedAt DESC;
END
