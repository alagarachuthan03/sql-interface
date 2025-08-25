<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <div style="margin: 20px;">
        <h2>Database Management</h2>
        <asp:TextBox ID="txtDbName" runat="server" Placeholder="Enter new DB name"></asp:TextBox>
        <asp:Button ID="btnCreateDb" runat="server" Text="Create Database" OnClick="btnCreateDb_Click" />
        <br />
        <br />

        <asp:DropDownList ID="ddlDatabases" runat="server"></asp:DropDownList>
        <asp:DropDownList ID="DropDownList1" runat="server"></asp:DropDownList>
        <asp:Button ID="btnUseDb" runat="server" Text="Use Selected DB" OnClick="btnUseDb_Click" />
        <br />
        <br />

        <h2>Users Table</h2>
        <asp:TextBox ID="txtName" runat="server" Placeholder="Name"></asp:TextBox>
        <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email"></asp:TextBox>
        <asp:Button ID="btnInsert" runat="server" Text="Insert" OnClick="btnInsert_Click" />
        <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
        <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
        <asp:Button ID="btnRead" runat="server" Text="Load Data" OnClick="btnRead_Click" />
        <br />
        <br />

        <asp:GridView ID="GridView1" runat="server" AutoGenerateSelectButton="True" OnSelectedIndexChanged="GridView1_SelectedIndexChanged"></asp:GridView>
        <br />

        <h2>Constraints</h2>
        <asp:Button ID="btnAddPK" runat="server" Text="Add Primary Key" OnClick="btnAddPK_Click" />
        <asp:Button ID="btnAddFK" runat="server" Text="Add Foreign Key" OnClick="btnAddFK_Click" />
    </div>
</asp:Content>
