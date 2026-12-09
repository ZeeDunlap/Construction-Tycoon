using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;


public static class IconTextBuilder
{
    private static readonly Regex TokenRegex =
        new(@"%([^%]+)%");

    public static void Build(
        VisualElement container,
        string template,
        System.Func<string, Texture2D> iconLookup)
    {
        container.Clear();

        int lastIndex = 0;
        // Iterate through each match following the Regex above
        foreach (Match match in TokenRegex.Matches(template))
        {
            // Text before token
            if (match.Index > lastIndex)
            {
                container.Add(new Label(
                    template.Substring(
                        lastIndex,
                        match.Index - lastIndex)));
            }

            // The expected icon token
            string token = match.Groups[1].Value;

            // Debug.Log("Looking up Icon: " + token);
            
            Texture2D icon = iconLookup(token);

            if (icon)
            {
                var image = new Image
                {
                    image = icon
                };

                image.style.width = 32;
                image.style.height = 32;
                image.style.marginLeft = 2;
                image.style.marginRight = 2;

                container.Add(image);
            }
            else
            {
                // Unknown token fallback
                container.Add(new Label(match.Value));
            }

            lastIndex = match.Index + match.Length;
        }

        // Remaining text
        if (lastIndex < template.Length)
        {
            container.Add(
                new Label(template.Substring(lastIndex)));
        }
    }
}
