<%@ Page Title="Log in · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="MovieBooking.Login" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <section class="auth">
        <div class="auth-art" aria-hidden="true">
            <div class="auth-stack">
                <img class="p1" src="Content/posters/neon-harbor.jpg" alt="" width="400" height="600" />
                <img class="p2" src="Content/posters/static-hearts.jpg" alt="" width="400" height="600" />
                <img class="p3" src="Content/posters/iron-orchard.jpg" alt="" width="400" height="600" />
            </div>
            <p class="auth-tagline">Your seat is waiting.</p>
            <p class="muted">Book in seconds, skip the queue.</p>
        </div>
        <div class="auth-card">
            <h1>Welcome back</h1>
            <p class="muted">Log in to book seats and see your tickets.</p>

            <asp:Label ID="lblMsg" runat="server" CssClass="alert" Visible="false" />

            <asp:Panel ID="pnlForm" runat="server">
                <label for="<%= txtEmail.ClientID %>">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" MaxLength="256" autocomplete="email" required="required" />

                <label for="<%= txtPassword.ClientID %>">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" MaxLength="128" autocomplete="current-password" required="required" />

                <asp:Button ID="btnLogin" runat="server" Text="Log in" CssClass="btn btn-primary btn-block" OnClick="btnLogin_Click" />
            </asp:Panel>

            <p class="switch">New here? <a href="Register.aspx">Create an account</a></p>
        </div>
    </section>
</asp:Content>
