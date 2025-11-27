<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm2.aspx.cs" Inherits="book.WebForm2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table border="1">
  
  

<table border="1" cellpadding="6" cellspacing="0">
  <!-- Header rows -->
  <tr>
    <th>id</th>
    <th>name</th>
    <th colspan="3" align="center">Vehicle</th>
    <th>year</th>
  </tr>
  <tr>
    <th></th>
    <th></th>
    <th>bike</th>
    <th>car</th>
    <th>cycle</th>
    <th></th>
  </tr>

  <!-- Data rows (arranged to match the picture's merged cells) -->
  <tr>
    <td>1</td>
    <td>Anu</td>
    <td>Duke</td>
    <!-- Baleno spans two rows (row 1 and 2) like in the picture -->
    <td rowspan="2">Baleno</td>
    <td>Nil</td>
    <td>2017</td>
  </tr>

  <tr>
    <td>2</td>
    <td>Vishnu</td>
    <td></td>
    <!-- car cell above is rowspaned into this row -->
    <td>Hero</td>
    <td></td>
  </tr>

  <tr>
    <td>3</td>
    <td>jinu</td>
    <td>R1</td>
    <td>City</td>
    <td>Hero</td>
    <td>2015</td>
  </tr>

  <tr>
    <td>4</td>
    <td>manu</td>
    <td>Ninja</td>
    <td>Audi</td>
    <td>axn</td>
    <td>2016</td>
  </tr>

  <tr>
    <td>5</td>
    <td>sanu</td>
    <td></td>
    <td>lamborgini</td>
    <td>nill</td>
    <td></td>
  </tr>
</table>
</table>

        </div>
    </form>
</body>
</html>
