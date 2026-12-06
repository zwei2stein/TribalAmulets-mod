using Verse;

namespace TribalAmulets
{
    // Reason why job was done
    public class AmuletJobExtension : DefModExtension
    {
        public string messageKey;

        public override IEnumerable<string> ConfigErrors()
        {
            foreach (var error in base.ConfigErrors())
                yield return error;

            if (messageKey.NullOrEmpty())
                yield return "messageKey is empty";
        }
    }
}
