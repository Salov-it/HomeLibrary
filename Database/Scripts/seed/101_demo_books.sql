
IF NOT EXISTS (SELECT 1 FROM Books WHERE ISBN = '9780735667457')
BEGIN
    EXEC Book_Insert
      @Title = 'CLR via C#',
      @Author = 'Jeffrey Richter',
      @PublishYear = 2012,
      @ISBN = '9780735667457',
      @ContentsXml =
      '<contents>
         <chapter number="1" title="CLR fundamentals"/>
         <chapter number="2" title="Memory management"/>
         <chapter number="3" title="Threading"/>
       </contents>'
END

IF NOT EXISTS (SELECT 1 FROM Books WHERE ISBN = '9781449373320')
BEGIN
    EXEC Book_Insert
      @Title = 'Designing Data-Intensive Applications',
      @Author = 'Martin Kleppmann',
      @PublishYear = 2017,
      @ISBN = '9781449373320',
      @ContentsXml =
      '<contents>
         <chapter number="1" title="Reliable systems"/>
         <chapter number="2" title="Scalability"/>
         <chapter number="3" title="Consistency"/>
       </contents>'
END

IF NOT EXISTS (SELECT 1 FROM Books WHERE ISBN = '9781617298301')
BEGIN
    EXEC Book_Insert
      @Title = 'ASP.NET Core in Action',
      @Author = 'Andrew Lock',
      @PublishYear = 2022,
      @ISBN = '9781617298301',
      @ContentsXml =
      '<contents>
         <chapter number="1" title="Introduction"/>
         <chapter number="2" title="MVC basics"/>
         <chapter number="3" title="Working with databases"/>
       </contents>'
END

IF NOT EXISTS (SELECT 1 FROM Books WHERE ISBN = '9780134494166')
BEGIN
    EXEC Book_Insert
      @Title = 'Clean Architecture',
      @Author = 'Robert C. Martin',
      @PublishYear = 2017,
      @ISBN = '9780134494166',
      @ContentsXml =
      '<contents>
         <chapter number="1" title="What is architecture"/>
         <chapter number="2" title="SOLID principles"/>
         <chapter number="3" title="Boundaries"/>
       </contents>'
END
