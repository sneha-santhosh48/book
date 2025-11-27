<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="book.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        p none {border-style:none;}
        p.dotted{
            border-style:dotted;
            border-width:medium;
            border-color:#98bf21;
        }
         p.dashed{
            border-style:dashed;
            border-width:medium;
            border-color:#98bf21;
        }
    </style>
   
   
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <p>The cinema of India, consisting of motion pictures made by the Indian film industry, has had a large effect on world cinema since the </p>
            <p class="dotted">second half of the 20th century.[7][8] Indian cinema is made up of various film industries, each focused on producing films in a specific language, such as Hindi, Bengali, Telugu, Tamil, Malayalam, Kannada, Marathi, Gujarati, Punjabi, Bhojpuri, Assamese, Odia and others.</p>
                <p class="dashed">second half of the 20th century.[7][8] Indian cinema is made up of various film industries></p>
        </div>
    </form>
</body>
</html>
