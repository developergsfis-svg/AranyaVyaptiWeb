<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SignIn.aspx.cs" Inherits="SignIn" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" lang="en">

    <script>
        // F5 / refresh: reload as a fresh GET so Login Type, Username and Password are all cleared
        (function () {
            var nav = (performance.getEntriesByType && performance.getEntriesByType('navigation')[0]) || null;
            var isReload = nav ? nav.type === 'reload'
                : (performance.navigation && performance.navigation.type === 1);
            if (isReload) { window.location.replace(window.location.pathname); }
        })();
        // Back/forward cache: also start clean
        window.addEventListener('pageshow', function (e) { if (e.persisted) { window.location.reload(); } });
</script>

<head id="Head1" runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover" />
    <meta name="theme-color" content="#07211c" />
    <meta name="google-site-verification" content="cV1_iKuElFdCHBVANY686Vd9Rza3RxpJp-engMC1wyo" />
    <title>Sign In | Karnataka Geo-Spatial Forest Information System</title>
    <link rel="shortcut icon" type="image/ico" href="Images/gis4.jpg" />

    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin="anonymous" />
    <link href="https://fonts.googleapis.com/css2?family=Fraunces:opsz,wght@9..144,600;9..144,700&family=Figtree:wght@400;500;600;700&display=swap" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css" rel="stylesheet" />

    <style>
        :root {
            --night: #07211c;
            --deep: #0f3d32;
            --fern: #2f8a62;
            --glow: #f2b45a;
            --ink: #14231d;
            --muted: #5b6b63;
            --line: #d9e3dd;
            --danger: #b3261e;
            --fs: 16px;
        }
        * { box-sizing: border-box; }
        html { font-size: var(--fs); -webkit-text-size-adjust: 100%; }
        body {
            margin: 0; font-family: "Figtree", "Segoe UI", Arial, sans-serif; color: var(--ink);
            background: var(--night);
        }
        :focus-visible { outline: 3px solid var(--glow); outline-offset: 2px; }

        /* ===== scene: dawn over the Western Ghats ===== */
        .scene {
            position: relative; overflow: hidden; isolation: isolate;
            min-height: 100vh; min-height: 100dvh;
            display: flex; flex-direction: column;
            background:
                radial-gradient(ellipse 60% 45% at 72% 78%, rgba(242,180,90,.55), transparent 70%),
                linear-gradient(180deg, #06201b 0%, #0d3a30 48%, #3c7a58 78%, #d9a45e 100%);
        }
        .sun {
            position: absolute; z-index: -2; width: clamp(120px, 22vw, 260px); aspect-ratio: 1; border-radius: 50%;
            right: 14%; bottom: 24%;
            background: radial-gradient(circle, #fff3cf 0%, #f6c673 45%, rgba(246,198,115,0) 72%);
        }
        .ridges { position: absolute; left: 0; right: 0; bottom: 0; width: 100%; height: 42%; z-index: -1; display: block; }

        /* ===== header ===== */
        .top {
            display: flex; align-items: center; justify-content: space-between; gap: 16px;
            padding: max(16px, env(safe-area-inset-top)) clamp(16px, 4vw, 48px) 0;
        }
        .brand { display: flex; align-items: center; gap: 12px; color: #fff; min-width: 0; }
        .brand img { width: 52px; height: 52px; flex: none; object-fit: contain; background: #fff; border-radius: 50%; padding: 4px; }
        .brand span { font-size: .85rem; line-height: 1.3; color: #d5e6dc; }
        .brand b { display: block; color: #fff; font-weight: 600; }
        .weather { display: flex; gap: 12px; flex-wrap: wrap; justify-content: flex-end; color: #d5e6dc; font-size: .8rem; text-align: right; }
        .weather span:empty { display: none; }

        /* ===== main ===== */
        .main {
            flex: 1; display: grid; grid-template-columns: minmax(0, 1.2fr) minmax(0, 440px);
            align-items: center; gap: clamp(24px, 6vw, 96px);
            padding: clamp(20px, 4vw, 48px) clamp(16px, 6vw, 96px);
        }
        .hero { color: #fff; }
        .hero .kn { margin: 0 0 12px; font-size: clamp(1.25rem, 2.6vw, 1.7rem); font-weight: 600; color: var(--glow); line-height: 1.35; }
        .hero h1 {
            margin: 0 0 18px; font-family: "Fraunces", Georgia, serif; font-weight: 700;
            font-size: clamp(1.85rem, 4.6vw, 3.6rem); line-height: 1.08; letter-spacing: -.01em; max-width: 14em;
        }
        .hero p.lead { margin: 0 0 26px; max-width: 32em; color: #d5e6dc; line-height: 1.6; font-size: 1.02rem; }
        .chief { display: inline-flex; align-items: center; gap: 12px; padding: 8px 18px 8px 8px; border-radius: 999px; background: rgba(255,255,255,.12); border: 1px solid rgba(255,255,255,.22); }
        .chief img { width: 46px; height: 46px; border-radius: 50%; object-fit: cover; border: 2px solid var(--glow); }
        .chief b { display: block; font-weight: 600; font-size: .95rem; }
        .chief span { font-size: .78rem; color: #d5e6dc; }

        /* ===== sign-in card ===== */
        .card {
            background: #fff; border-radius: 20px; padding: clamp(24px, 4vw, 36px);
            box-shadow: 0 30px 60px -24px rgba(0,0,0,.55);
        }
        .card h2 { margin: 0 0 4px; font-family: "Fraunces", Georgia, serif; font-size: 1.7rem; }
        .card .sub { margin: 0 0 22px; color: var(--muted); font-size: .92rem; line-height: 1.45; }

        .field { margin-bottom: 16px; }
        .field label { display: block; margin-bottom: 6px; font-size: .84rem; font-weight: 600; }
        .control { position: relative; }
        .control > i { position: absolute; left: 14px; top: 50%; transform: translateY(-50%); color: var(--fern); pointer-events: none; }
        .control select, .control input[type=text], .control input[type=password] {
            width: 100%; height: 50px; padding: 0 14px 0 42px; font: inherit; font-size: 16px; /* 16px stops iOS zoom */
            color: var(--ink); background: #f6f9f7; border: 1.5px solid var(--line); border-radius: 12px;
            transition: border-color .15s, box-shadow .15s, background .15s;
        }
        .control select {
            appearance: none; -webkit-appearance: none; padding-right: 40px; text-overflow: ellipsis;
            background-image: url("data:image/svg+xml,%3Csvg xmlns='http://www.w3.org/2000/svg' width='14' height='9' viewBox='0 0 14 9'%3E%3Cpath d='M1 1l6 6 6-6' fill='none' stroke='%232f8a62' stroke-width='2' stroke-linecap='round'/%3E%3C/svg%3E");
            background-repeat: no-repeat; background-position: right 15px center;
        }
        .control select:focus, .control input:focus {
            outline: none; background-color: #fff; border-color: var(--fern); box-shadow: 0 0 0 4px rgba(47,138,98,.2);
        }

        .control input.has-toggle { padding-right: 48px; }
.pw-toggle {
    position: absolute; right: 6px; top: 50%; transform: translateY(-50%);
    width: 38px; height: 38px; border: 0; background: transparent; cursor: pointer;
    color: var(--fern); font-size: 1rem; border-radius: 8px;
}
.pw-toggle:hover { background: #e8f3ed; }

        .error { display: block; min-height: 1.2em; margin: 4px 0 0; font-size: .86rem; font-weight: 600; color: var(--danger); }
        .actions { margin-top: 18px; }
        .actions a.btn {
            display: flex; align-items: center; justify-content: center; gap: 10px;
            min-height: 52px; width: 100%; padding: 0 18px; border-radius: 12px; text-decoration: none;
            font-weight: 700; font-size: 1rem; color: #fff; cursor: pointer; -webkit-tap-highlight-color: transparent;
            background: linear-gradient(135deg, var(--fern), var(--deep));
            box-shadow: 0 10px 20px -10px rgba(15,61,50,.8); transition: transform .1s, filter .15s;
        }
        .actions a.btn:hover { filter: brightness(1.1); }
        .actions a.btn:active { transform: translateY(1px); }
        .actions a.btn + a.btn { margin-top: 10px; }
        .note { margin: 18px 0 0; padding-top: 14px; border-top: 1px solid var(--line); font-size: .8rem; color: var(--muted); line-height: 1.5; }

        /* ===== autocomplete ===== */
        .ui-autocomplete {
            position: absolute; z-index: 1000; max-height: 220px; overflow: auto; list-style: none;
            margin: 4px 0 0; padding: 6px; background: #fff; border: 1px solid var(--line); border-radius: 12px;
            box-shadow: 0 16px 30px -12px rgba(0,0,0,.4); font-size: 1rem;
        }
        .ui-menu-item a, .ui-menu-item div { display: block; padding: 11px 12px; border-radius: 8px; cursor: pointer; text-decoration: none; color: var(--ink); }
        .ui-state-hover, .ui-state-focus, .ui-state-active, .ui-menu-item a.ui-state-hover { background: #e8f3ed; }

        /* ===== footer (sits over the dark ridges) ===== */
        .foot {
            display: flex; flex-wrap: wrap; align-items: center; justify-content: space-between; gap: 10px 24px;
            padding: 14px clamp(16px, 4vw, 48px) max(14px, env(safe-area-inset-bottom));
            color: #cfe2d8; font-size: .8rem;
        }
        .foot i.loc { color: var(--glow); margin-right: 6px; }
        .social { display: flex; gap: 8px; }
        .social a { width: 38px; height: 38px; display: grid; place-items: center; border-radius: 50%; color: #fff; text-decoration: none; border: 1px solid rgba(255,255,255,.3); }
        .social a:hover { background: var(--glow); color: var(--night); border-color: var(--glow); }
        .tools { display: flex; align-items: center; gap: 14px; flex-wrap: wrap; }
        .fontsize { display: flex; gap: 6px; }
        .fontsize button { font: inherit; color: #fff; background: transparent; min-width: 36px; height: 32px; border: 1px solid rgba(255,255,255,.3); border-radius: 8px; cursor: pointer; }
        .fontsize button:hover { background: rgba(255,255,255,.15); }

        @media (prefers-reduced-motion: no-preference) {
            .card { animation: rise .6s cubic-bezier(.2,.7,.2,1) both; }
            @keyframes rise { from { opacity: 0; transform: translateY(18px); } to { opacity: 1; transform: none; } }
        }

        /* ===== tablet ===== */
        @media (max-width: 960px) {
            .main { grid-template-columns: minmax(0, 520px); justify-content: center; gap: 24px; }
            .hero { text-align: center; }
            .hero h1, .hero p.lead { margin-left: auto; margin-right: auto; }
            .sun { right: 10%; bottom: 30%; }
        }

        /* ===== phone ===== */
        @media (max-width: 560px) {
            .brand img { width: 44px; height: 44px; }
            .brand span { font-size: .78rem; }
            .weather span:nth-child(3), .weather span:nth-child(4) { display: none; } /* keep place + temperature */
            .main { padding: 8px 12px 20px; align-content: start; gap: 18px; }
            .hero p.lead, .chief { display: none; }
            .hero h1 { font-size: 1.6rem; margin-bottom: 0; }
            .card { border-radius: 18px; padding: 22px 18px; }
            .card h2 { font-size: 1.45rem; }
            .foot { justify-content: center; text-align: center; }
            .tools { justify-content: center; }
            .ridges { height: 30%; }
        }
        /* short landscape phones */
        @media (max-height: 520px) and (orientation: landscape) {
            .hero p.lead, .chief { display: none; }
            .main { padding-top: 8px; }
        }
    </style>

  <link rel="stylesheet" href="https://code.jquery.com/ui/1.11.4/themes/smoothness/jquery-ui.css" />
<script src="https://code.jquery.com/jquery-1.11.3.min.js"></script>
<script src="https://code.jquery.com/ui/1.11.4/jquery-ui.min.js"></script>

<script type="text/javascript">
    // Enter key -> click whichever sign-in button is currently visible
    $(document).keypress(function (e) {
        if (e.which == 13) {
            // don't fire while the autocomplete menu is open
            if ($('.ui-autocomplete:visible').length) return;
            e.preventDefault();

            var btn = document.getElementById('<%= btnOTPSubmit.ClientID %>')
            || document.getElementById('<%= btnSubmit.ClientID %>');
        if (!btn) return;                       // not rendered yet (OTP not generated)

        var href = btn.getAttribute('href') || '';
        if (href.indexOf('javascript:') === 0) {
            new Function(href.substring(11))(); // runs __doPostBack(...)
        } else {
            btn.click();
        }
    }
});


    $(document).ready(function () {

        var txt = $('#<%= txtUsername.ClientID %>');

        $('#btnTogglePwd').on('click', function () {
            var pwd = $('#<%= txtPassword.ClientID %>');
            var show = pwd.attr('type') === 'password';
            pwd.attr('type', show ? 'text' : 'password');
            $('#pwdIcon').toggleClass('fa-eye', !show).toggleClass('fa-eye-slash', show);
            $(this).attr('aria-label', show ? 'Hide password' : 'Show password');
            pwd.focus();
        });

    var loginDropdown = $('#<%= ddlLoginType.ClientID %>');

    var serviceUrl = '<%= ResolveUrl("~/SignIn.aspx/SearchAutocomplete") %>';

    txt.autocomplete({

        minLength: 1,
        delay: 250,

        source: function (request, response) {

            var loginType = loginDropdown.val();

            console.log("Login Type:", loginType);
            console.log("Search Text:", request.term);

            if (!loginType || loginType === "0") {
                response([]);
                return;
            }

            $.ajax({

                type: "POST",

                url: serviceUrl,

                data: JSON.stringify({
                    pre: request.term,
                    loginType: loginType
                }),

                contentType: "application/json; charset=utf-8",

                dataType: "json",

                success: function (data) {

                    console.log("Complete AJAX Response:", data);

                    if (data && data.d) {

                        console.log("Username List:", data.d);

                        response(data.d);

                    }
                    else {

                        console.log("No username data returned");

                        response([]);
                    }
                },

                error: function (xhr, status, error) {

                    console.log("AJAX Error:", error);
                    console.log("HTTP Status:", xhr.status);
                    console.log("Response Text:", xhr.responseText);

                    response([]);
                }

            });

        },

        select: function (event, ui) {

            txt.val(ui.item.value);

            $('#hdnsearchVal').val(ui.item.value);
            $("#lnkHdnSubmit")[0].click();
            // Do not automatically submit the login form here.
            // Allow the user to enter the password.

            return false;
        }

    });

    // Clear autocomplete when Login Type changes.
    loginDropdown.on("change", function () {

        txt.val("");

        txt.autocomplete("close");

    });

});

</script>

    <script>
        async function fetchWeather(lat, lon) {
            const apiKey = '97dcf547ecf1d62efbcb55ef6f912b12';
            const url = 'https://api.openweathermap.org/data/2.5/weather?lat=' + lat + '&lon=' + lon + '&units=metric&appid=' + apiKey;
            try {
                const response = await fetch(url);
                if (!response.ok) { throw new Error('Network response was not ok'); }
                displayWeather(await response.json());
            } catch (error) {
                console.error('Error fetching weather data:', error);
            }
        }
        function displayWeather(data) {
            document.getElementById('weatherLocation').innerText = data.name;
            document.getElementById('weatherTemperature').innerText = data.main.temp + '\u00B0C';
            document.getElementById('weatherDescription').innerText = data.weather[0].description;
        }
        function updateTime() {
            const options = { weekday: 'short', year: 'numeric', month: '2-digit', day: '2-digit', hour: '2-digit', minute: '2-digit' };
            document.getElementById('weatherDate').innerText = new Date().toLocaleDateString('en-GB', options);
        }
        function getLocation() {
            if (navigator.geolocation) {
                navigator.geolocation.getCurrentPosition(function (p) {
                    fetchWeather(p.coords.latitude, p.coords.longitude);
                }, function (err) { console.error(err.message); });
            }
        }
        function setFont(px) { document.documentElement.style.setProperty('--fs', px + 'px'); }

        window.onload = function () {
            getLocation();
            updateTime();
            setInterval(updateTime, 30000);
        };
    </script>
</head>
<body>
   <form id="form1" runat="server" autocomplete="off">
        <div class="scene">
            <div class="sun" aria-hidden="true"></div>
            <svg class="ridges" viewBox="0 0 1440 400" preserveAspectRatio="none" aria-hidden="true">
                <path fill="#2c6b50" opacity=".85" d="M0 190 C120 120 220 110 330 160 C450 215 540 90 680 100 C820 110 900 200 1030 170 C1150 140 1290 80 1440 150 L1440 400 L0 400 Z" />
                <path fill="#154b3b" d="M0 260 C140 200 250 230 380 250 C520 272 600 170 760 190 C910 208 1000 280 1150 250 C1260 228 1360 190 1440 220 L1440 400 L0 400 Z" />
                <path fill="#07211c" d="M0 330 C160 290 280 320 420 330 C580 342 680 280 840 296 C1000 312 1100 350 1240 330 C1330 318 1390 300 1440 306 L1440 400 L0 400 Z" />
            </svg>

            <header class="top">
                <%--<div class="brand">
                    <img src="images/old-image.png" alt="Government of Karnataka emblem" />
                    <span><b>Karnataka Forest Department</b>Government of Karnataka</span>
                </div>--%>
                <div class="weather" aria-live="polite">
                    <span id="weatherLocation"></span>
                    <span id="weatherTemperature"></span>
                    <span id="weatherDescription"></span>
                    <span id="weatherDate"></span>
                </div>
            </header>

            <main class="main">
                <section class="hero">
                    <p class="kn">ಕರ್ನಾಟಕ ಭೌಗೋಳಿಕ ಅರಣ್ಯ ಮಾಹಿತಿ ವ್ಯವಸ್ಥೆ</p>
                    <h1 id="geoTitle">Karnataka Geo-Spatial Forest Information System</h1>
                    <p class="lead">Forest boundaries, working plans, land records and field registers, available to every office from circle to beat.</p>
                   <%-- <div class="chief">
                        <img src="Photo/BPRavi.jpg" alt="B.P. Ravi" />
                        <div><b>B.P. Ravi</b><span>PCCF / HOFF</span></div>
                    </div>--%>
                </section>

                <section class="card" aria-labelledby="signinTitle">
                    <h2 id="signinTitle">Sign in</h2>
                    <p class="sub">Choose your office level, then enter your office name.</p>

                    <div class="field">
                        <label for="ddlLoginType">Login type</label>
                        <div class="control">
                            <i class="fa-solid fa-sitemap"></i>
                            <asp:DropDownList ID="ddlLoginType"
                                runat="server"
                                ClientIDMode="Static"
                                AutoPostBack="true"
                                OnSelectedIndexChanged="ddlLoginType_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                    </div>

                    <div class="field">
                        <label for="txtUsername">User name</label>
                        <div class="control">
                            <i class="fa-solid fa-user"></i>
                            <asp:TextBox ID="txtUsername" runat="server" placeholder="Start typing your office name" autocomplete="off"></asp:TextBox>
                        </div>
                    </div>

                   <div class="field">
                    <label for="txtPassword">Password or OTP</label>
                    <div class="control">
                        <i class="fa-solid fa-lock"></i>
                        <asp:TextBox ID="txtPassword" runat="server" placeholder="Password" TextMode="Password"
                            CssClass="has-toggle" autocomplete="off"></asp:TextBox>
                        <button type="button" class="pw-toggle" id="btnTogglePwd"
                                aria-label="Show password" title="Show / hide password">
                            <i class="fa-solid fa-eye" id="pwdIcon"></i>
                        </button>
                    </div>
                </div>

                    <asp:Label ID="lblError" runat="server" CssClass="error" role="alert"></asp:Label>
                    <asp:HiddenField ID="HiddenField2" runat="server" />

                    <div class="actions">
                        <asp:LinkButton ID="lnkGenerateOTP" Visible="false" OnClick="lnkGenerateOTP_Click" runat="server" CssClass="btn" ValidationGroup="Validate">
                            <i class="fa-solid fa-paper-plane"></i> Generate ODP
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnOTPSubmit" OnClick="btnOTPSubmit_Click" runat="server" CssClass="btn" ValidationGroup="Validate" Visible="false">
                            <i class="fa-solid fa-right-to-bracket"></i> Sign in with OTP
                        </asp:LinkButton>
                        <asp:LinkButton ID="btnSubmit" OnClick="btnSubmit_Click" runat="server" CssClass="btn" ValidationGroup="Validate" Visible="false">
                            <i class="fa-solid fa-right-to-bracket"></i> KGIDNO LOG IN
                        </asp:LinkButton>
                    </div>

                    <p class="note">An ODP is valid for the whole day. If your mobile number is missing, update your profile after signing in.</p>
                </section>
            </main>

            <footer class="foot">
                <div><i class="fas fa-map-marker-alt loc"></i>ICT Center, Aranya Bhavan, Malleshwaram 18th Cross, Bengaluru</div>
                <div class="social">
                    <a onclick="return Confirmfun();" href="https://www.instagram.com/aranya.kfd" target="_blank" rel="noopener" aria-label="Instagram"><i class="fab fa-instagram"></i></a>
                    <a onclick="return Confirmfun();" href="https://www.facebook.com/aranya.kfd" target="_blank" rel="noopener" aria-label="Facebook"><i class="fab fa-facebook-f"></i></a>
                    <a onclick="return Confirmfun();" href="https://twitter.com/aranya.kfd" target="_blank" rel="noopener" aria-label="Twitter"><i class="fab fa-twitter"></i></a>
                    <a onclick="return Confirmfun();" href="https://mail.gov.in" target="_blank" rel="noopener" aria-label="Email"><i class="fas fa-envelope"></i></a>
                    <a onclick="return Confirmfun();" href="https://youtube.com/c/aranyakfd" target="_blank" rel="noopener" aria-label="YouTube"><i class="fab fa-youtube"></i></a>
                </div>
                <div class="tools">
                    <div id="footerText">
                        Visitors<span id="hits" runat="server"></span>
                        &nbsp;|&nbsp; Today<span id="Span1" runat="server"></span>
                        <asp:Label ID="lbltodayvisiters" runat="server" ForeColor="White"></asp:Label>
                    </div>
                    <div class="fontsize" role="group" aria-label="Text size">
                        <button type="button" onclick="setFont(18)" aria-label="Increase text size">A+</button>
                        <button type="button" onclick="setFont(16)" aria-label="Default text size">A</button>
                        <button type="button" onclick="setFont(14)" aria-label="Decrease text size">A-</button>
                    </div>
                </div>
            </footer>
        </div>

        <asp:LinkButton ID="lnkHdnSubmit" ClientIDMode="Static" Style="display: none" OnClick="lnkHdnSubmit_Click" runat="server"></asp:LinkButton>
        <asp:HiddenField runat="server" ID="hdnsearchVal" ClientIDMode="Static" />
    </form>
</body>
</html>
