IF NOT EXISTS (
    SELECT 1 FROM sys.xml_schema_collections WHERE name = 'ContentsSchema'
)
BEGIN
    CREATE XML SCHEMA COLLECTION ContentsSchema AS
    N'
    <xsd:schema xmlns:xsd="http://www.w3.org/2001/XMLSchema">
      <xsd:element name="contents">
        <xsd:complexType>
          <xsd:sequence>
            <xsd:element name="chapter" maxOccurs="unbounded">
              <xsd:complexType>
                <xsd:attribute name="number" type="xsd:int" use="required"/>
                <xsd:attribute name="title" type="xsd:string" use="required"/>
              </xsd:complexType>
            </xsd:element>
          </xsd:sequence>
        </xsd:complexType>
      </xsd:element>
    </xsd:schema>'
END
