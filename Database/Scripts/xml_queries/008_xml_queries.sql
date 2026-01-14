
SELECT *
FROM Books
WHERE ContentsXml.exist('/contents/chapter[@title="Работа с базой данных"]') = 1;

SELECT 
    b.Id,
    b.Title,
    c.value('@number','int') AS ChapterNumber,
    c.value('@title','nvarchar(200)') AS ChapterTitle
FROM Books b
CROSS APPLY b.ContentsXml.nodes('/contents/chapter') AS T(c);
