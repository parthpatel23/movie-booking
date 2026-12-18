<%@ Page Title="Book seats · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Book.aspx.cs" Inherits="MovieBooking.Book" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <p class="crumb"><a href="Movies.aspx">&larr; All movies</a></p>

    <section class="book">
        <img class="poster book-poster" src="<%: PosterUrl %>" alt="" width="400" height="600" />

        <div class="book-body">
            <h1><asp:Literal ID="litTitle" runat="server" Mode="Encode" /></h1>
            <p class="meta">
                <span class="badge"><asp:Literal ID="litRating" runat="server" Mode="Encode" /></span>
                <asp:Literal ID="litMeta" runat="server" Mode="Encode" />
            </p>
            <p class="synopsis"><asp:Literal ID="litSynopsis" runat="server" Mode="Encode" /></p>

            <asp:Label ID="lblMsg" runat="server" CssClass="alert alert-error" Visible="false" />

            <asp:Panel ID="pnlForm" runat="server" CssClass="book-form">
                <label for="<%= ddlShows.ClientID %>">Show</label>
                <asp:DropDownList ID="ddlShows" runat="server" />

                <label for="<%= ddlSeats.ClientID %>">Seats <span class="hint">up to <%= MaxSeats %> per booking</span></label>
                <asp:DropDownList ID="ddlSeats" runat="server" />

                <div class="total" id="total" data-price="<%: PricePerSeat %>">
                    <span>Total</span>
                    <strong id="totalValue"><asp:Literal ID="litTotal" runat="server" Mode="Encode" /></strong>
                </div>

                <asp:Button ID="btnBook" runat="server" Text="Confirm booking" CssClass="btn btn-primary btn-block" OnClick="btnBook_Click" />
            </asp:Panel>

            <asp:PlaceHolder ID="phNoShows" runat="server" Visible="false">
                <p class="empty">There are no upcoming shows with free seats for this movie.</p>
            </asp:PlaceHolder>
        </div>
    </section>
</asp:Content>
