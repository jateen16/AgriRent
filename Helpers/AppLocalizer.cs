using System.Collections.Generic;
using System.Globalization;

namespace AgricultureEquipmentRental.Helpers;

/// <summary>
/// Provides translations for UI strings in Hindi (hi-IN) and Marathi (mr-IN).
/// English is the default fallback — if a key is not found, the key itself is returned.
/// </summary>
public static class AppLocalizer
{
    private static readonly Dictionary<string, Dictionary<string, string>> _translations = new()
    {
        ["hi-IN"] = new Dictionary<string, string>
        {
            // === Navbar / Layout ===
            ["Home"] = "मुखपृष्ठ",
            ["Marketplace"] = "बाज़ार",
            ["Privacy"] = "गोपनीयता",
            ["Privacy Policy"] = "गोपनीयता नीति",
            ["Login"] = "लॉगिन",
            ["Register"] = "पंजीकरण",
            ["Logout"] = "लॉगआउट",
            ["Profile"] = "प्रोफ़ाइल",
            ["Dashboard"] = "डैशबोर्ड",
            ["My Dashboard"] = "मेरा डैशबोर्ड",
            ["My Profile"] = "मेरी प्रोफ़ाइल",
            ["My Bookings"] = "मेरी बुकिंग",
            ["My Equipment"] = "मेरे उपकरण",
            ["Booking Requests"] = "बुकिंग अनुरोध",
            ["Notifications"] = "सूचनाएँ",
            ["Signed in as"] = "के रूप में साइन इन",

            // === Homepage Hero ===
            ["Government CHC & Private Machinery Hub"] = "सरकारी CHC और निजी मशीनरी केंद्र",
            ["Modern Farm Equipment on Demand"] = "मांग पर आधुनिक कृषि उपकरण",
            ["Empowering farmers across Maharashtra with affordable, certified agricultural machinery. Rent tractors, harvesters, rotavators, and precision seeders with instant booking and pickup QR passes."] =
                "महाराष्ट्र भर के किसानों को सस्ती, प्रमाणित कृषि मशीनरी से सशक्त बनाना। ट्रैक्टर, हार्वेस्टर, रोटावेटर और सीड ड्रिल तुरंत बुक करें और QR पास प्राप्त करें।",
            ["Equipment Type"] = "उपकरण प्रकार",
            ["All Machinery Categories"] = "सभी मशीनरी श्रेणियाँ",
            ["Location (District / Taluka)"] = "स्थान (जिला / तालुका)",
            ["Find Equipment"] = "उपकरण खोजें",

            // === Marketplace ===
            ["Agricultural Machinery Marketplace"] = "कृषि मशीनरी बाज़ार",
            ["Browse and book verified tractors, harvesters, rotavators, and implements from verified local farmers and CHCs."] = 
                "सत्यापित स्थानीय किसानों और CHC से ट्रैक्टर, हार्वेस्टर, रोटावेटर और उपकरण ब्राउज़ और बुक करें।",
            ["Machines Available"] = "मशीनें उपलब्ध",
            ["Filters"] = "फ़िल्टर",
            ["Clear All"] = "सभी साफ़ करें",
            ["Category"] = "श्रेणी",
            ["All Categories"] = "सभी श्रेणियाँ",
            ["Rental Start Date"] = "किराया प्रारंभ तिथि",
            ["Rental End Date"] = "किराया समाप्ति तिथि",
            ["Apply Filters"] = "फ़िल्टर लागू करें",

            // === Statistics ===
            ["Verified Machines"] = "प्रमाणित मशीनें",
            ["Registered Farmers"] = "पंजीकृत किसान",
            ["Government CHC Centers"] = "सरकारी CHC केंद्र",
            ["Districts in Maharashtra"] = "महाराष्ट्र के जिले",

            // === Category Section ===
            ["Browse by Equipment Category"] = "उपकरण श्रेणी के अनुसार ब्राउज़ करें",
            ["Select a category to view verified machinery ready for your farming operations."] =
                "अपने कृषि कार्यों के लिए प्रमाणित मशीनरी देखने हेतु श्रेणी चुनें।",
            ["View All Marketplace"] = "पूरा बाज़ार देखें",

            // === Featured Section ===
            ["Featured Machinery Near You"] = "आपके पास की विशेष मशीनरी",
            ["Top-rated machinery available for instant hire with verified condition guarantee."] =
                "तत्काल किराये के लिए उपलब्ध शीर्ष-रेटेड मशीनरी, प्रमाणित स्थिति गारंटी के साथ।",
            ["Explore All"] = "सभी देखें",
            ["Daily Rate"] = "दैनिक दर",
            ["Security Deposit"] = "सुरक्षा जमा",
            ["View Details & Book"] = "विवरण देखें और बुक करें",
            ["reviews"] = "समीक्षाएँ",

            // === How It Works ===
            ["How AgriRent Works"] = "AgriRent कैसे काम करता है",
            ["Simple, transparent, and hassle-free machinery rentals in 3 quick steps."] =
                "3 आसान चरणों में सरल, पारदर्शी और परेशानी-मुक्त मशीनरी किराया।",
            ["Search & Select"] = "खोजें और चुनें",
            ["Browse tractors, harvesters, and sprayers by district, rates, and verified customer ratings."] =
                "जिला, दरों और प्रमाणित ग्राहक रेटिंग के अनुसार ट्रैक्टर, हार्वेस्टर और स्प्रेयर ब्राउज़ करें।",
            ["Book & Pay Online"] = "ऑनलाइन बुक करें और भुगतान करें",
            ["Lock your rental dates with real-time collision prevention and pay securely via UPI, Card, or Pay-on-Pickup."] =
                "रियल-टाइम टक्कर रोकथाम के साथ अपनी किराये की तारीखें लॉक करें और UPI, कार्ड या पिकअप पर भुगतान करें।",
            ["Scan QR & Harvest"] = "QR स्कैन करें और कटाई करें",
            ["Show your digital pickup pass to the owner, inspect the equipment, and commence your agricultural operations."] =
                "मालिक को अपना डिजिटल पिकअप पास दिखाएँ, उपकरण का निरीक्षण करें और अपने कृषि कार्य शुरू करें।",

            // === Testimonials ===
            ["What Farmers Say"] = "किसान क्या कहते हैं",
            ["Real experiences from farmers who improved crop yield with AgriRent machinery."] =
                "AgriRent मशीनरी से फसल उत्पादन बढ़ाने वाले किसानों के वास्तविक अनुभव।",
            ["Rented"] = "किराये पर लिया",

            // === CTA ===
            ["Ready to Upgrade Your Agricultural Operations?"] = "क्या आप अपने कृषि कार्यों को अपग्रेड करने के लिए तैयार हैं?",
            ["Join thousands of farmers and equipment owners across Maharashtra today."] =
                "आज ही महाराष्ट्र भर के हजारों किसानों और उपकरण मालिकों से जुड़ें।",
            ["Register Free Account"] = "मुफ़्त खाता बनाएँ",
            ["Browse Marketplace"] = "बाज़ार ब्राउज़ करें",

            // === Footer ===
            ["© 2026 - Agriculture Farm Equipment Rental System"] = "© 2026 - कृषि उपकरण किराया प्रणाली",
            ["Agriculture Farm Equipment Rental System"] = "कृषि उपकरण किराया प्रणाली",

            // === Common ===
            ["/day"] = "/दिन",
            ["Available"] = "उपलब्ध",
            ["Pending"] = "लंबित",
            ["Approved"] = "स्वीकृत",
            ["Rejected"] = "अस्वीकृत",
            ["Confirmed"] = "पुष्टि",
            ["In Use"] = "उपयोग में",
            ["Completed"] = "पूर्ण",
            ["Cancelled"] = "रद्द",
        },

        ["mr-IN"] = new Dictionary<string, string>
        {
            // === Navbar / Layout ===
            ["Home"] = "मुखपृष्ठ",
            ["Marketplace"] = "बाजारपेठ",
            ["Privacy"] = "गोपनीयता",
            ["Privacy Policy"] = "गोपनीयता धोरण",
            ["Login"] = "लॉगिन",
            ["Register"] = "नोंदणी",
            ["Logout"] = "बाहेर पडा",
            ["Profile"] = "प्रोफाइल",
            ["Dashboard"] = "डॅशबोर्ड",
            ["My Dashboard"] = "माझा डॅशबोर्ड",
            ["My Profile"] = "माझी प्रोफाइल",
            ["My Bookings"] = "माझी बुकिंग्ज",
            ["My Equipment"] = "माझी यंत्रसामग्री",
            ["Booking Requests"] = "बुकिंग विनंत्या",
            ["Notifications"] = "सूचना",
            ["Signed in as"] = "म्हणून साइन इन केले",

            // === Homepage Hero ===
            ["Government CHC & Private Machinery Hub"] = "सरकारी CHC आणि खाजगी यंत्र केंद्र",
            ["Modern Farm Equipment on Demand"] = "मागणीनुसार आधुनिक शेती उपकरणे",
            ["Empowering farmers across Maharashtra with affordable, certified agricultural machinery. Rent tractors, harvesters, rotavators, and precision seeders with instant booking and pickup QR passes."] =
                "महाराष्ट्रभरातील शेतकऱ्यांना परवडणाऱ्या, प्रमाणित शेती यंत्रसामग्रीद्वारे सक्षम करणे। ट्रॅक्टर, हार्वेस्टर, रोटाव्हेटर आणि सीड ड्रिल तात्काळ बुक करा आणि QR पास मिळवा.",
            ["Equipment Type"] = "उपकरण प्रकार",
            ["All Machinery Categories"] = "सर्व यंत्रसामग्री श्रेणी",
            ["Location (District / Taluka)"] = "स्थान (जिल्हा / तालुका)",
            ["Find Equipment"] = "उपकरणे शोधा",

            // === Marketplace ===
            ["Agricultural Machinery Marketplace"] = "कृषी यंत्रसामग्री बाजारपेठ",
            ["Browse and book verified tractors, harvesters, rotavators, and implements from verified local farmers and CHCs."] = 
                "प्रमाणित स्थानिक शेतकरी आणि CHC कडून ट्रॅक्टर, हार्वेस्टर, रोटाव्हेटर आणि अवजारे ब्राउझ आणि बुक करा.",
            ["Machines Available"] = "यंत्रे उपलब्ध",
            ["Filters"] = "फिल्टर",
            ["Clear All"] = "सर्व साफ करा",
            ["Category"] = "श्रेणी",
            ["All Categories"] = "सर्व श्रेणी",
            ["Rental Start Date"] = "भाडे सुरू होण्याची तारीख",
            ["Rental End Date"] = "भाडे संपण्याची तारीख",
            ["Apply Filters"] = "फिल्टर लागू करा",

            // === Statistics ===
            ["Verified Machines"] = "प्रमाणित यंत्रे",
            ["Registered Farmers"] = "नोंदणीकृत शेतकरी",
            ["Government CHC Centers"] = "सरकारी CHC केंद्रे",
            ["Districts in Maharashtra"] = "महाराष्ट्रातील जिल्हे",

            // === Category Section ===
            ["Browse by Equipment Category"] = "उपकरण श्रेणीनुसार शोधा",
            ["Select a category to view verified machinery ready for your farming operations."] =
                "तुमच्या शेतीच्या कामांसाठी तयार प्रमाणित यंत्रसामग्री पाहण्यासाठी श्रेणी निवडा.",
            ["View All Marketplace"] = "संपूर्ण बाजारपेठ पहा",

            // === Featured Section ===
            ["Featured Machinery Near You"] = "तुमच्या जवळची वैशिष्ट्यीकृत यंत्रे",
            ["Top-rated machinery available for instant hire with verified condition guarantee."] =
                "तात्काळ भाड्यासाठी उपलब्ध सर्वोच्च-रेटेड यंत्रे, प्रमाणित स्थिती हमीसह.",
            ["Explore All"] = "सर्व पहा",
            ["Daily Rate"] = "दैनिक दर",
            ["Security Deposit"] = "सुरक्षा अनामत",
            ["View Details & Book"] = "तपशील पहा आणि बुक करा",
            ["reviews"] = "पुनरावलोकने",

            // === How It Works ===
            ["How AgriRent Works"] = "AgriRent कसे काम करते",
            ["Simple, transparent, and hassle-free machinery rentals in 3 quick steps."] =
                "3 सोप्या चरणांमध्ये सरळ, पारदर्शक आणि त्रासमुक्त यंत्र भाडे.",
            ["Search & Select"] = "शोधा आणि निवडा",
            ["Browse tractors, harvesters, and sprayers by district, rates, and verified customer ratings."] =
                "जिल्हा, दर आणि प्रमाणित ग्राहक रेटिंगनुसार ट्रॅक्टर, हार्वेस्टर आणि स्प्रेयर शोधा.",
            ["Book & Pay Online"] = "ऑनलाइन बुक करा आणि पैसे भरा",
            ["Lock your rental dates with real-time collision prevention and pay securely via UPI, Card, or Pay-on-Pickup."] =
                "रिअल-टाइम टक्कर प्रतिबंधासह तुमच्या भाड्याच्या तारखा लॉक करा आणि UPI, कार्ड किंवा पिकअपवर सुरक्षितपणे पैसे भरा.",
            ["Scan QR & Harvest"] = "QR स्कॅन करा आणि कापणी करा",
            ["Show your digital pickup pass to the owner, inspect the equipment, and commence your agricultural operations."] =
                "मालकाला तुमचा डिजिटल पिकअप पास दाखवा, उपकरणाची तपासणी करा आणि तुमच्या शेतीच्या कामाला सुरुवात करा.",

            // === Testimonials ===
            ["What Farmers Say"] = "शेतकरी काय म्हणतात",
            ["Real experiences from farmers who improved crop yield with AgriRent machinery."] =
                "AgriRent यंत्रसामग्रीने पीक उत्पादन वाढवलेल्या शेतकऱ्यांचे वास्तविक अनुभव.",
            ["Rented"] = "भाड्याने घेतले",

            // === CTA ===
            ["Ready to Upgrade Your Agricultural Operations?"] = "तुमच्या शेती कामांना अपग्रेड करण्यास तयार आहात?",
            ["Join thousands of farmers and equipment owners across Maharashtra today."] =
                "आजच महाराष्ट्रभरातील हजारो शेतकरी आणि उपकरण मालकांशी जोडले जा.",
            ["Register Free Account"] = "मोफत खाते तयार करा",
            ["Browse Marketplace"] = "बाजारपेठ पहा",

            // === Footer ===
            ["© 2026 - Agriculture Farm Equipment Rental System"] = "© 2026 - कृषी उपकरणे भाडे प्रणाली",
            ["Agriculture Farm Equipment Rental System"] = "कृषी उपकरणे भाडे प्रणाली",

            // === Common ===
            ["/day"] = "/दिवस",
            ["Available"] = "उपलब्ध",
            ["Pending"] = "प्रलंबित",
            ["Approved"] = "मंजूर",
            ["Rejected"] = "नाकारले",
            ["Confirmed"] = "पुष्टी",
            ["In Use"] = "वापरात",
            ["Completed"] = "पूर्ण",
            ["Cancelled"] = "रद्द",
        }
    };

    /// <summary>
    /// Gets the translated string for the given key in the current UI culture.
    /// Falls back to the key itself if no translation is found (i.e. returns English).
    /// </summary>
    public static string T(string key)
    {
        var culture = CultureInfo.CurrentUICulture.Name;

        if (_translations.TryGetValue(culture, out var dict) && dict.TryGetValue(key, out var value))
        {
            return value;
        }

        return key; // Fallback = English (the key IS the English text)
    }
}
