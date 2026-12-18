<%@ Page Title="My tickets · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyTickets.aspx.cs" Inherits="MovieBooking.MyTickets" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <h1>My tickets</h1>
        <p class="muted">Show this at the cinema entrance. Upcoming shows first.</p>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="alert alert-ok" Visible="false" />

    <asp:PlaceHolder ID="phUpcoming" runat="server" Visible="false">
        <h2 class="list-title">Upcoming <span class="count"><%: UpcomingCount %></span></h2>
        <asp:Repeater ID="rptUpcoming" runat="server" ItemType="System.Data.DataRowView" EnableViewState="false">
            <HeaderTemplate><div class="ticket-list"></HeaderTemplate>
            <ItemTemplate><%# RenderTicket(Item) %></ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phPast" runat="server" Visible="false">
        <h2 class="list-title">Past <span class="count"><%: PastCount %></span></h2>
        <asp:Repeater ID="rptPast" runat="server" ItemType="System.Data.DataRowView" EnableViewState="false">
            <HeaderTemplate><div class="ticket-list"></HeaderTemplate>
            <ItemTemplate><%# RenderTicket(Item) %></ItemTemplate>
            <FooterTemplate></div></FooterTemplate>
        </asp:Repeater>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <div class="empty empty-big">
            <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M4 5h16a1 1 0 0 1 1 1v3a2 2 0 0 0 0 4v3a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-3a2 2 0 0 0 0-4V6a1 1 0 0 1 1-1zm5 2v2m0 2v2m0 2v2" /></svg>
            <p>No tickets yet.</p>
            <a class="btn btn-primary" href="Movies.aspx">Browse movies</a>
        </div>
    </asp:PlaceHolder>
</asp:Content>
