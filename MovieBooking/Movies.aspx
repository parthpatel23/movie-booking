<%@ Page Title="Now showing · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movies.aspx.cs" Inherits="MovieBooking.Movies" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-head">
        <h1>Now showing</h1>
        <p class="muted">Pick a movie to see its shows and book seats.</p>
    </div>

    <asp:Repeater ID="rptMovies" runat="server" ItemType="System.Data.DataRowView">
        <HeaderTemplate><div class="movie-grid"></HeaderTemplate>
        <ItemTemplate>
            <article class="movie-card">
                <img class="poster" src="<%#: PosterUrl(Item["Poster"]) %>" alt="<%#: Item["Title"] %> poster" width="400" height="600" loading="lazy" />
                <div class="movie-body">
                    <h2><%#: Item["Title"] %></h2>
                    <p class="meta">
                        <span class="badge"><%#: Item["Rating"] %></span>
                        <%#: Item["Genre"] %> · <%#: Duration(Item["DurationMinutes"]) %>
                    </p>
                    <p class="synopsis"><%#: Item["Synopsis"] %></p>
                    <div class="movie-foot">
                        <span class="price"><%#: Money(Item["Price"]) %> <small>/ seat</small></span>
                        <%# (int)Item["UpcomingShows"] > 0
                              ? "<a class=\"btn btn-primary btn-sm\" href=\"Book.aspx?movieId=" + Item["Id"] + "\">Book · " + Item["UpcomingShows"] + " shows</a>"
                              : "<span class=\"soldout\">No shows left</span>" %>
                    </div>
                </div>
            </article>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <p class="empty">No movies yet. Run <code>database/seed.sql</code> to add the sample movies.</p>
    </asp:PlaceHolder>
</asp:Content>
