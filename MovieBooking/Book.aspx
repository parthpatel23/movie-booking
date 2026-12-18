<%@ Page Title="Book seats · Movie Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Book.aspx.cs" Inherits="MovieBooking.Book" %>

<asp:Content ID="Main" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero hero-compact">
        <img class="hero-bg" src="<%: PosterUrl %>" alt="" />
        <div class="hero-inner">
            <img class="hero-poster" src="<%: PosterUrl %>" alt="<%: MovieTitle %> poster" width="400" height="600" />
            <div class="hero-text">
                <a class="crumb" href="Movies.aspx">&larr; All movies</a>
                <h1><%: MovieTitle %></h1>
                <p class="meta">
                    <span class="badge"><%: MovieRating %></span>
                    <%: MovieMeta %>
                </p>
                <p class="hero-synopsis"><%: MovieSynopsis %></p>
            </div>
        </div>
    </section>

    <asp:Label ID="lblMsg" runat="server" CssClass="alert alert-error" Visible="false" />

    <asp:PlaceHolder ID="phBooking" runat="server">
        <div class="book-layout">
            <div class="book-steps">
                <section class="step">
                    <h2 class="step-title"><span class="step-no">1</span> Pick a show</h2>
                    <div class="day-tabs" id="dayTabs" role="tablist" aria-label="Show date" hidden>
                        <asp:Repeater ID="rptDayTabs" runat="server" ItemType="MovieBooking.ShowDay" EnableViewState="false">
                            <ItemTemplate>
                                <button type="button" class="day-tab" role="tab" data-day="<%#: Item.Index %>" aria-selected="false">
                                    <span class="day-tab-name"><%#: Item.TabName %></span>
                                    <span class="day-tab-num"><%#: Item.DayNumber %></span>
                                    <span class="day-tab-month"><%#: Item.Month %></span>
                                </button>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                    <asp:Repeater ID="rptDays" runat="server" ItemType="MovieBooking.ShowDay" EnableViewState="false">
                        <ItemTemplate>
                            <div class="day" data-day="<%#: Item.Index %>" role="tabpanel">
                                <h3 class="day-title"><%#: Item.Label %><%# Item.Label != Item.Date ? " <small>" + HttpUtility.HtmlEncode(Item.Date) + "</small>" : "" %></h3>
                                <div class="show-chips">
                                    <asp:Repeater runat="server" ItemType="MovieBooking.ShowSlot" DataSource="<%# Item.Shows %>">
                                        <ItemTemplate>
                                            <label class="show-chip<%# Item.Left < 10 ? " low" : "" %>">
                                                <input type="radio" name="show" value="<%#: Item.Id %>" data-left="<%#: Item.Left %>" data-label="<%#: Item.Summary %>"<%# Item.Selected ? " checked" : "" %> />
                                                <span class="show-time"><%#: Item.Time %></span>
                                                <span class="show-info"><%#: Item.Screen %> · <%#: Item.Left %> left</span>
                                            </label>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </section>

                <section class="step">
                    <h2 class="step-title"><span class="step-no">2</span> How many seats?</h2>
                    <div class="seat-chips">
                        <% for (int i = 1; i <= MaxSeats; i++) { %>
                        <label class="seat-chip">
                            <input type="radio" name="seats" value="<%= i %>"<%= i == SelectedSeats ? " checked" : "" %> />
                            <span><%= i %></span>
                        </label>
                        <% } %>
                    </div>
                    <p class="hint" id="seatHint">Up to <%= MaxSeats %> seats per booking.</p>
                </section>
            </div>

            <aside class="summary" id="summary" data-price="<%: PricePerSeat %>">
                <h2>Your booking</h2>
                <dl>
                    <dt>Movie</dt><dd><%: MovieTitle %></dd>
                    <dt>Show</dt><dd id="sumShow">Pick a show</dd>
                    <dt>Seats</dt><dd id="sumSeats"><%= SelectedSeats %> × <%: PriceLabel %></dd>
                </dl>
                <div class="summary-total">
                    <span>Total</span>
                    <strong id="totalValue"><%: TotalLabel %></strong>
                </div>
                <asp:Button ID="btnBook" runat="server" Text="Confirm booking" CssClass="btn btn-primary btn-block" OnClick="btnBook_Click" />
                <p class="hint">Seats are held the moment you confirm.</p>
            </aside>
        </div>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phNoShows" runat="server" Visible="false">
        <p class="empty">There are no upcoming shows with free seats for this movie. <a href="Movies.aspx">See other movies</a></p>
    </asp:PlaceHolder>
</asp:Content>
