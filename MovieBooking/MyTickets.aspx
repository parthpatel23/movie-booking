<%@ Page Title="My tickets · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyTickets.aspx.cs" Inherits="MovieBooking.MyTickets" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <h1>My tickets</h1>
        <p class="muted">Upcoming shows first, then past ones.</p>
    </div>

    <asp:Label ID="lblMsg" runat="server" CssClass="alert alert-ok" Visible="false" />

    <asp:Repeater ID="rptTickets" runat="server" ItemType="System.Data.DataRowView">
        <HeaderTemplate><div class="ticket-list"></HeaderTemplate>
        <ItemTemplate>
            <article class="ticket<%# (bool)Item["IsPast"] ? " past" : "" %><%# (int)Item["Id"] == BookedId ? " new" : "" %>">
                <img class="ticket-poster" src="<%#: PosterUrl(Item["Poster"]) %>" alt="" width="80" height="120" loading="lazy" />
                <div class="ticket-main">
                    <h2><%#: Item["Title"] %></h2>
                    <p class="when"><%#: ShowTime(Item["ShowDateTime"]) %> · <%#: Item["Screen"] %></p>
                    <p class="muted small">Booked <%#: ShowTime(Item["BookedAt"]) %></p>
                </div>
                <div class="ticket-stub">
                    <span class="ticket-no">#<%#: Convert.ToInt32(Item["Id"]).ToString("D5") %></span>
                    <span><strong><%#: Item["Seats"] %></strong> seat<%# (int)Item["Seats"] == 1 ? "" : "s" %></span>
                    <span class="price"><%#: Money(Item["TotalPrice"]) %></span>
                </div>
            </article>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <p class="empty">No tickets yet. <a href="Movies.aspx">Browse movies</a> to book your first show.</p>
    </asp:PlaceHolder>
</asp:Content>
