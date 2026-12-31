using System.ComponentModel;
namespace Announcer.Langs
{
    public class DE : ILang
    {
        [Description("CASSIE message when scan starts")]
        public string ScanStartMessageCassie { get; set; } = "FULL FACILITY SCAN IN {LENGTH} SECONDS";

        [Description("Caption when scan starts")]
        public string ScanStartMessageCaption { get; set; } = "Kompletter Anlagen-Scan in {LENGTH} Sekunden";

        [Description("CASSIE message when nobody is detected")]
        public string ScanNobodyMessageCassie { get; set; } = "SCAN COMPLETE . NO PERSONNEL OR SCPSUBJECTS DETECTED";

        [Description("Caption when nobody is detected")]
        public string ScanNobodyMessageCaption { get; set; } = "Scan abgeschlossen. Keine Subjekte erkannt";

        [Description("CASSIE message for scan complete prefix")]
        public string ScanCompleteCassie { get; set; } = "SCANNED FACILITY . FOUND ";

        [Description("Caption for scan complete prefix")]
        public string ScanCompleteCaption { get; set; } = "Anlage gescannt. Gefunden ";

        [Description("CASSIE format for SCP count (singular)")]
        public string ScpSingularCassie { get; set; } = "{COUNT} SCPSUBJECT";

        [Description("CASSIE format for SCP count (plural)")]
        public string ScpPluralCassie { get; set; } = "{COUNT} SCPSUBJECTS";

        [Description("Caption format for SCP count (singular)")]
        public string ScpSingularCaption { get; set; } = "{COUNT} SCP";

        [Description("Caption format for SCP count (plural)")]
        public string ScpPluralCaption { get; set; } = "{COUNT} SCPs";

        [Description("CASSIE format for Class-D count (singular)")]
        public string ClassDSingularCassie { get; set; } = "{COUNT} CLASSD PERSONNEL";

        [Description("CASSIE format for Class-D count (plural)")]
        public string ClassDPluralCassie { get; set; } = "{COUNT} CLASSD PERSONNEL";

        [Description("Caption format for Class-D count (singular)")]
        public string ClassDSingularCaption { get; set; } = "{COUNT} Klasse-D";

        [Description("Caption format for Class-D count (plural)")]
        public string ClassDPluralCaption { get; set; } = "{COUNT} Klasse-D";

        [Description("CASSIE format for Facility Guard count (singular)")]
        public string GuardSingularCassie { get; set; } = "{COUNT} FACILITY GUARD";

        [Description("CASSIE format for Facility Guard count (plural)")]
        public string GuardPluralCassie { get; set; } = "{COUNT} FACILITY GUARDS";

        [Description("Caption format for Facility Guard count (singular)")]
        public string GuardSingularCaption { get; set; } = "{COUNT} Einrichtungswache";

        [Description("Caption format for Facility Guard count (plural)")]
        public string GuardPluralCaption { get; set; } = "{COUNT} Einrichtungswachen";

        [Description("CASSIE format for Chaos Insurgent count (singular)")]
        public string ChaosSingularCassie { get; set; } = "{COUNT} CHAOS INSURGENT";

        [Description("CASSIE format for Chaos Insurgent count (plural)")]
        public string ChaosPluralCassie { get; set; } = "{COUNT} CHAOS INSURGENTS";

        [Description("Caption format for Chaos Insurgent count (singular)")]
        public string ChaosSingularCaption { get; set; } = "{COUNT} Chaos-Aufruhrer";

        [Description("Caption format for Chaos Insurgent count (plural)")]
        public string ChaosPluralCaption { get; set; } = "{COUNT} Chaos-Aufruhrer";

        [Description("CASSIE format for MTF count (singular)")]
        public string MtfSingularCassie { get; set; } = "{COUNT} MTFUNIT";

        [Description("CASSIE format for MTF count (plural)")]
        public string MtfPluralCassie { get; set; } = "{COUNT} MTFUNITS";

        [Description("Caption format for MTF count (singular)")]
        public string MtfSingularCaption { get; set; } = "{COUNT} MTF";

        [Description("Caption format for MTF count (plural)")]
        public string MtfPluralCaption { get; set; } = "{COUNT} MTFs";

        [Description("CASSIE format for Scientist count (singular)")]
        public string ScientistSingularCassie { get; set; } = "{COUNT} SCIENTIST";

        [Description("CASSIE format for Scientist count (plural)")]
        public string ScientistPluralCassie { get; set; } = "{COUNT} SCIENTISTS";

        [Description("Caption format for Scientist count (singular)")]
        public string ScientistSingularCaption { get; set; } = "{COUNT} Wissenschaftler";

        [Description("Caption format for Scientist count (plural)")]
        public string ScientistPluralCaption { get; set; } = "{COUNT} Wissenschaftler";

        [Description("CASSIE format for other teams (singular)")]
        public string OtherSingularCassie { get; set; } = "{COUNT} UNKNOWN PERSONNEL";

        [Description("CASSIE format for other teams (plural)")]
        public string OtherPluralCassie { get; set; } = "{COUNT} UNKNOWN PERSONNEL";

        [Description("Caption format for other teams (singular)")]
        public string OtherSingularCaption { get; set; } = "{COUNT} Unbekanntes Subjekt";

        [Description("Caption format for other teams (plural)")]
        public string OtherPluralCaption { get; set; } = "{COUNT} Unbekannte Subjekte";
}   }