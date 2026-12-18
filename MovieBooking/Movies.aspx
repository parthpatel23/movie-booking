<%@ Page Title="Now showing · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movies.aspx.cs" Inherits="MovieBooking.Movies" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <asp:PlaceHolder ID="phHero" runat="server" Visible="false">
        <section class="hero">
            <img class="hero-bg" src="<%: HeroPoster %>" alt="" />
            <div class="hero-inner">
                <img class="hero-poster" src="<%: HeroPoster %>" alt="<%: HeroTitle %> poster" width="400" height="600" />
                <div class="hero-text">
                    <span class="eyebrow">Next up</span>
                    <h1><%: HeroTitle %></h1>
                    <p class="meta">
                        <span class="badge"><%: HeroRating %></span>
                        <%: HeroMeta %>
                    </p>
                    <p class="hero-synopsis"><%: HeroSynopsis %></p>
                    <div class="hero-actions">
                        <a class="btn btn-primary" href="<%: HeroLink %>">Book tickets</a>
                        <span class="hero-when">
                            <svg viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="12" r="9" /><path d="M12 7v5l3 2" /></svg>
                            <%: HeroNextShow %>
                        </span>
                    </div>
                </div>
            </div>
        </section>
    </asp:PlaceHolder>

    <div class="section-head">
        <div>
            <h2 class="section-title">Now showing</h2>
            <p class="muted">Pick a movie to see its shows and book seats.</p>
        </div>
        <div class="chips" id="genreFilter" role="group" aria-label="Filter by genre">
            <button type="button" class="chip is-active" data-genre="">All</button>
            <asp:Repeater ID="rptGenres" runat="server" ItemType="System.String">
                <ItemTemplate><button type="button" class="chip" data-genre="<%#: Item %>"><%#: Item %></button></ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <asp:Repeater ID="rptMovies" runat="server" ItemType="System.Data.DataRowView">
        <HeaderTemplate><div class="movie-grid"></HeaderTemplate>
        <ItemTemplate>
            <article class="movie-card<%# HasShows(Item) ? "" : " is-soldout" %>" data-genre="<%#: Item["Genre"] %>">
                <a class="movie-link" href="<%#: HasShows(Item) ? "Book.aspx?movieId=" + Item["Id"] : "#" %>"<%# HasShows(Item) ? "" : " aria-disabled=\"true\" tabindex=\"-1\"" %>>
                    <span class="poster-wrap">
                        <img class="poster" src="<%#: PosterUrl(Item["Poster"]) %>" alt="<%#: Item["Title"] %> poster" width="400" height="600" loading="lazy" />
                        <span class="poster-rating"><%#: Item["Rating"] %></span>
                        <span class="poster-cta"><%# HasShows(Item) ? "Book now" : "No shows left" %></span>
                    </span>
                    <span class="movie-body">
                        <span class="movie-title"><%#: Item["Title"] %></span>
                        <span class="meta"><%#: Item["Genre"] %> · <%#: Duration(Item["DurationMinutes"]) %></span>
                        <span class="movie-foot">
                            <span class="next"><%#: NextShow(Item) %></span>
                            <span class="price"><%#: Money(Item["Price"]) %></span>
                        </span>
                    </span>
                </a>
            </article>
        </ItemTemplate>
        <FooterTemplate></div></FooterTemplate>
    </asp:Repeater>

    <p class="empty" id="filterEmpty" hidden>No movies in this genre right now.</p>

    <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
        <p class="empty">No movies yet. Run <code>database/seed.sql</code> to add the sample movies.</p>
    </asp:PlaceHolder>
</asp:Content>
