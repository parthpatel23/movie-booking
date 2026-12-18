<%@ Page Title="Sign up · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="MovieBooking.Register" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <section class="auth">
        <div class="auth-art" aria-hidden="true">
            <div class="auth-stack">
                <img class="p1" src="Content/posters/paper-kites.jpg" alt="" width="400" height="600" />
                <img class="p2" src="Content/posters/midnight-ledger.jpg" alt="" width="400" height="600" />
                <img class="p3" src="Content/posters/last-monsoon.jpg" alt="" width="400" height="600" />
            </div>
            <p class="auth-tagline">Join in under a minute.</p>
            <p class="muted">Pick a movie, pick a show, done.</p>
        </div>
        <div class="auth-card">
            <h1>Create an account</h1>
            <p class="muted">It takes a few seconds. Then pick a movie and a show.</p>

            <asp:Label ID="lblMsg" runat="server" CssClass="alert alert-error" Visible="false" />

            <asp:Panel ID="pnlForm" runat="server">
                <label for="<%= txtName.ClientID %>">Name</label>
                <asp:TextBox ID="txtName" runat="server" MaxLength="100" autocomplete="name" required="required" />

                <label for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="256" autocomplete="email" required="required" />

                <label for="<%= txtPassword.ClientID %>">Password <span class="hint">at least 8 characters</span></label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="128" autocomplete="new-password" required="required" />

                <label for="<%= txtConfirm.ClientID %>">Confirm password</label>
                <asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" MaxLength="128" autocomplete="new-password" required="required" />

                <asp:Button ID="btnRegister" runat="server" Text="Create account" CssClass="btn btn-primary btn-block" OnClick="btnRegister_Click" />
            </asp:Panel>

            <p class="switch">Already registered? <a href="Login.aspx">Log in</a></p>
        </div>
    </section>
</asp:Content>
