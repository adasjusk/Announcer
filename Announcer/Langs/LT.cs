using System.ComponentModel;
namespace Announcer.Langs
{
    public class LT : ILang
    {
        [Description("CASSIE message when scan starts")]
        public string ScanStartMessageCassie { get; set; } = "FULL FACILITY SCAN IN {LENGTH} SECONDS";

        [Description("Caption when scan starts")]
        public string ScanStartMessageCaption { get; set; } = "Pilnas zaideju skenavimas po {LENGTH} sekundziu";

        [Description("CASSIE message when nobody is detected")]
        public string ScanNobodyMessageCassie { get; set; } = "SCAN COMPLETE . NO PERSONNEL OR SCPSUBJECTS DETECTED";

        [Description("Caption when nobody is detected")]
        public string ScanNobodyMessageCaption { get; set; } = "Skenavimas baigtas. Objektu nerasta";

        [Description("CASSIE message for scan complete prefix")]
        public string ScanCompleteCassie { get; set; } = "SCANNED FACILITY . FOUND ";

        [Description("Caption for scan complete prefix")]
        public string ScanCompleteCaption { get; set; } = "Objektas nuskenuotas. Rasta ";

        [Description("CASSIE format for SCP count (singular)")]
        public string ScpSingularCassie { get; set; } = "{COUNT} SCPSUBJECT";

        [Description("CASSIE format for SCP count (plural)")]
        public string ScpPluralCassie { get; set; } = "{COUNT} SCPSUBJECTS";

        [Description("Caption format for SCP count (singular)")]
        public string ScpSingularCaption { get; set; } = "{COUNT} SCP";

        [Description("Caption format for SCP count (plural)")]
        public string ScpPluralCaption { get; set; } = "{COUNT} SCP";

        [Description("CASSIE format for Class-D count (singular)")]
        public string ClassDSingularCassie { get; set; } = "{COUNT} CLASSD PERSONNEL";

        [Description("CASSIE format for Class-D count (plural)")]
        public string ClassDPluralCassie { get; set; } = "{COUNT} CLASSD PERSONNEL";

        [Description("Caption format for Class-D count (singular)")]
        public string ClassDSingularCaption { get; set; } = "{COUNT} D-Klase";

        [Description("Caption format for Class-D count (plural)")]
        public string ClassDPluralCaption { get; set; } = "{COUNT} D-Klase";

        [Description("CASSIE format for Facility Guard count (singular)")]
        public string GuardSingularCassie { get; set; } = "{COUNT} FACILITY GUARD";

        [Description("CASSIE format for Facility Guard count (plural)")]
        public string GuardPluralCassie { get; set; } = "{COUNT} FACILITY GUARDS";

        [Description("Caption format for Facility Guard count (singular)")]
        public string GuardSingularCaption { get; set; } = "{COUNT} Objekto Sargas";

        [Description("Caption format for Facility Guard count (plural)")]
        public string GuardPluralCaption { get; set; } = "{COUNT} Objekto Sargai";

        [Description("CASSIE format for Chaos Insurgent count (singular)")]
        public string ChaosSingularCassie { get; set; } = "{COUNT} CHAOS INSURGENT";

        [Description("CASSIE format for Chaos Insurgent count (plural)")]
        public string ChaosPluralCassie { get; set; } = "{COUNT} CHAOS INSURGENTS";

        [Description("Caption format for Chaos Insurgent count (singular)")]
        public string ChaosSingularCaption { get; set; } = "{COUNT} Chaoso Sukilelis";

        [Description("Caption format for Chaos Insurgent count (plural)")]
        public string ChaosPluralCaption { get; set; } = "{COUNT} Chaoso Sukileliai";

        [Description("CASSIE format for MTF count (singular)")]
        public string MtfSingularCassie { get; set; } = "{COUNT} MTFUNIT";

        [Description("CASSIE format for MTF count (plural)")]
        public string MtfPluralCassie { get; set; } = "{COUNT} MTFUNITS";

        [Description("Caption format for MTF count (singular)")]
        public string MtfSingularCaption { get; set; } = "{COUNT} MTF";

        [Description("Caption format for MTF count (plural)")]
        public string MtfPluralCaption { get; set; } = "{COUNT} MTF";

        [Description("CASSIE format for Scientist count (singular)")]
        public string ScientistSingularCassie { get; set; } = "{COUNT} SCIENTIST";

        [Description("CASSIE format for Scientist count (plural)")]
        public string ScientistPluralCassie { get; set; } = "{COUNT} SCIENTISTS";

        [Description("Caption format for Scientist count (singular)")]
        public string ScientistSingularCaption { get; set; } = "{COUNT} Mokslininkas";

        [Description("Caption format for Scientist count (plural)")]
        public string ScientistPluralCaption { get; set; } = "{COUNT} Mokslininkai";

        [Description("CASSIE format for other teams (singular)")]
        public string OtherSingularCassie { get; set; } = "{COUNT} UNKNOWN PERSONNEL";

        [Description("CASSIE format for other teams (plural)")]
        public string OtherPluralCassie { get; set; } = "{COUNT} UNKNOWN PERSONNEL";

        [Description("Caption format for other teams (singular)")]
        public string OtherSingularCaption { get; set; } = "{COUNT} Nezinomas objektas";

        [Description("Caption format for other teams (plural)")]
        public string OtherPluralCaption { get; set; } = "{COUNT} Nezinomi objektai";
}   }