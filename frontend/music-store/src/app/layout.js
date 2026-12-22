import { Vazirmatn } from "next/font/google";
import "./globals.css";
import Footer from "./(main)/Components/footer/Footer";


const vazirmatn = Vazirmatn({
    subsets: ["arabic"],
    weight: ["300", "400", "500", "600", "700"],
    display: "swap",
});

export const metadata = {
    title: "Music Store | Santur Atelier",
    description: "فروشگاه تخصصی سنتور و مضراب؛ انتخابی برای علاقه‌مندان به موسیقی اصیل ایرانی.",
};

export default function RootLayout({ children }) {
    return (
        <html lang="fa" dir="rtl">
            <body className={`${vazirmatn.className} antialiased`}>
                {children}

                <Footer />
            </body>
        </html>
    );
}
