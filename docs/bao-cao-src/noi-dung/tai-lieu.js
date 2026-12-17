'use strict';
module.exports = (T) => {
  const tl = [
    'W3C, *Extensible Markup Language (XML) 1.0 (Fifth Edition)*, W3C Recommendation, 2008.',
    'W3C, *XML Schema Part 1: Structures (Second Edition)* và *XML Schema Part 2: Datatypes (Second Edition)*, W3C Recommendation, 2004.',
    'W3C, *XML Path Language (XPath) Version 1.0*, W3C Recommendation, 1999.',
    'W3C, *XSL Transformations (XSLT) Version 1.0*, W3C Recommendation, 1999.',
    'E. R. Harold, W. S. Means, *XML in a Nutshell*, 3rd ed., O’Reilly Media, 2004.',
    'M. Kay, *XSLT 2.0 and XPath 2.0 Programmer’s Reference*, 4th ed., Wiley/Wrox, 2008.',
    'Microsoft Learn, *XML Documents and Data* (System.Xml — XmlDocument, XmlReader, XmlSchemaSet, XslCompiledTransform), tài liệu .NET Framework 4.8.',
    'Microsoft Learn, *LINQ to XML overview*, tài liệu .NET.',
    'Quốc hội, *Bộ luật Lao động* số 45/2019/QH14, 2019.',
    'Quốc hội, *Luật Bảo hiểm xã hội* số 41/2024/QH15, 2024.',
    'Chính phủ, *Nghị định 293/2025/NĐ-CP quy định mức lương tối thiểu đối với người lao động làm việc theo hợp đồng lao động*, 2025.',
  ];
  return [
    T.h1x('Tài liệu tham khảo'),
    ...tl.map((t, i) => T.p('[' + (i + 1) + '] ' + t, { khongThut: true })),
  ];
};
