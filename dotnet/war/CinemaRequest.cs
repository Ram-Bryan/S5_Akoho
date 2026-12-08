using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace cinema;

/// <summary>
/// Helpers de compatibilité avec les JSP Java : les pages Java lisent les paramètres
/// indifféremment depuis l'URL (GET) ou le corps du formulaire (POST), et naviguent
/// avec des liens de la forme <c>?but=cinema/.../*.jsp</c>.
/// </summary>
public static class CinemaRequest
{
    /// <summary>
    /// Fusionne Query et Form comme le fait <c>request.getParameter</c> en Java :
    /// la query string est lue en premier, puis le corps du formulaire, et la
    /// première valeur rencontrée pour une clé est conservée.
    /// </summary>
    public static IDictionary<string, string> Merge(HttpRequest request)
    {
        Dictionary<string, string> values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (request == null) return values;

        foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> item in request.Query)
        {
            if (!values.ContainsKey(item.Key)) values[item.Key] = item.Value.ToString();
        }

        if (request.HasFormContentType)
        {
            foreach (KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues> item in request.Form)
            {
                if (!values.ContainsKey(item.Key)) values[item.Key] = item.Value.ToString();
            }
        }

        return values;
    }

    public static string Get(IDictionary<string, string> values, string name)
    {
        if (values == null || string.IsNullOrEmpty(name)) return string.Empty;
        return values.TryGetValue(name, out string value) ? (value ?? string.Empty) : string.Empty;
    }

    public static string Get(HttpRequest request, string name)
    {
        return Get(Merge(request), name);
    }

    /// <summary>
    /// Convertit un chemin Java (par exemple <c>cinema/film/film-fiche.jsp</c>) en
    /// route Razor. Les traitements génériques restent sur leurs pages dédiées.
    /// </summary>
    public static string JavaRoute(string target)
    {
        string value = (target ?? string.Empty).Trim();
        if (value.StartsWith("/", StringComparison.Ordinal)) value = value.Substring(1);

        if (value.Equals("apresTarif.jsp", StringComparison.OrdinalIgnoreCase))
            return "/cinema/apresTarif";
        if (value.Equals("apresMultiple.jsp", StringComparison.OrdinalIgnoreCase))
            return "/cinema/apresMultiple";
        if (value.Equals("cinema/salle/ui/apresSalleVisuelle.jsp", StringComparison.OrdinalIgnoreCase))
            return "/cinema/salle/ui/apresSalleVisuelle";

        value = value.Replace(".jsp", string.Empty, StringComparison.OrdinalIgnoreCase);
        return "/" + value.TrimStart('/');
    }

    /// <summary>
    /// Traduit le paramètre <c>bute</c> des JSP (qui peut contenir un suffixe
    /// <c>&amp;id=...</c>) en URL Razor en conservant ce suffixe.
    /// </summary>
    public static string TranslateJavaReturnUrl(string bute)
    {
        if (string.IsNullOrWhiteSpace(bute)) return "/";

        string target = bute.Trim();
        string extra = string.Empty;
        int separator = target.IndexOf('&');
        if (separator >= 0)
        {
            extra = target.Substring(separator + 1);
            target = target.Substring(0, separator);
        }

        if (target.StartsWith("/", StringComparison.Ordinal))
        {
            string direct = target;
            return string.IsNullOrWhiteSpace(extra) ? direct : AppendQuery(direct, extra);
        }

        string url = JavaRoute(target);
        return string.IsNullOrWhiteSpace(extra) ? url : AppendQuery(url, extra);
    }

    public static string AppendQuery(string url, string extra)
    {
        if (string.IsNullOrWhiteSpace(extra)) return url;
        char separator = url.Contains('?') ? '&' : '?';
        return url + separator + extra.TrimStart('&');
    }

    public static string AppendQuery(string url, string name, string value)
    {
        if (string.IsNullOrWhiteSpace(name)) return url;
        char separator = url.Contains('?') ? '&' : '?';
        return url + separator + Uri.EscapeDataString(name) + "=" + Uri.EscapeDataString(value ?? string.Empty);
    }

    /// <summary>Indique si la query string contient déjà la clé demandée.</summary>
    public static bool HasQueryKey(string url, string name)
    {
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(name)) return false;
        int marker = url.IndexOf('?');
        if (marker < 0 || marker == url.Length - 1) return false;

        foreach (string pair in url.Substring(marker + 1).Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int equals = pair.IndexOf('=');
            string key = equals >= 0 ? pair.Substring(0, equals) : pair;
            if (Uri.UnescapeDataString(key).Equals(name, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }
}
