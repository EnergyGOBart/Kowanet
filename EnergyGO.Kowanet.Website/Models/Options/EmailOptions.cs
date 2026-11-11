namespace EnergyGO.Kowanet.Website.Models.Options
{
    public class EmailOptions
    {
        /// <summary>
        ///    The Lettermint project sending token (<c>lm_...</c>).
        /// </summary>
        public string ProjectToken { get; set; }

        /// <summary>
        ///    The address that receives the contact form messages.
        /// </summary>
        public string Recipient { get; set; }
    }
}
