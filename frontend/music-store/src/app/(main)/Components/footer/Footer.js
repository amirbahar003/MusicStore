import Link from "next/link";
import { FaInstagram, FaTelegramPlane, FaSpotify, FaSoundcloud, FaYoutube } from "react-icons/fa";
import { Mail, Headphones, Music2 } from "lucide-react";

// نام برند و اطلاعات تماس را با مقادیر واقعی عوض کن
const BRAND = "MusicStore";
const SUPPORT_ID = "musicstore_support";
const EMAIL = "info@musicstore.ir";

const usefulLinks = [
    { label: "قوانین و مقررات", href: "/terms" },
    { label: "تیکت پشتیبانی", href: "/support" },
    { label: "درباره ما", href: "/about" },
    { label: "تماس با ما", href: "/contact" },
];

const courses = [
    { label: "آموزش پیانو", href: "/courses/piano" },
    { label: "آموزش گیتار", href: "/courses/guitar" },
    { label: "آموزش ویولن", href: "/courses/violin" },
    { label: "آموزش درامز", href: "/courses/drums" },
];

const socials = [
    { label: "Telegram", href: "#", Icon: FaTelegramPlane },
    { label: "Instagram", href: "#", Icon: FaInstagram },
    { label: "Spotify", href: "#", Icon: FaSpotify },
    { label: "SoundCloud", href: "#", Icon: FaSoundcloud },
    { label: "YouTube", href: "#", Icon: FaYoutube },
];

const focusRing = "focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-[#C5A46D]";

/* ردیف کلاویه‌ی پیانو بالای کادر؛ بعد از این جایگاه‌ها در هر اکتاو کلید سیاه هست */
const BLACK_AFTER = [0, 1, 3, 4, 5];

function PianoKeys() {
    return (
        <div aria-hidden="true" dir="ltr" className="flex h-9 border-b border-[#C5A46D]/20">
            {Array.from({ length: 35 }, (_, i) => (
                <span key={i} className="relative flex-1 border-r border-[#C5A46D]/20 transition-colors duration-500 last:border-r-0 hover:bg-[#163D2D]">
                    {BLACK_AFTER.includes(i % 7) && i < 34 && <span className="pointer-events-none absolute -right-[30%] top-0 z-10 h-5 w-[60%] rounded-b-sm bg-[#080D0B]" />}
                </span>
            ))}
        </div>
    );
}

/* عنوان ستون با سه میله‌ی کوچک اکولایزر */
function ColumnTitle({ children }) {
    return (
        <h3 className="mb-6 flex items-center gap-2.5 text-lg font-bold text-[#F0EBDD]">
            <span aria-hidden="true" className="flex h-4 items-end gap-0.5">
                <i className="h-2 w-0.5 bg-[#C5A46D]" />
                <i className="h-4 w-0.5 bg-[#C5A46D]" />
                <i className="h-3 w-0.5 bg-[#C5A46D]" />
            </span>
            {children}
        </h3>
    );
}

function LinkColumn({ title, items }) {
    return (
        <nav aria-label={title}>
            <ColumnTitle>{title}</ColumnTitle>
            <ul className="space-y-2">
                {items.map(({ label, href }) => (
                    <li key={href}>
                        <Link
                            href={href}
                            className={`group -mx-3 flex w-fit items-center gap-2.5 rounded-lg px-3 py-1.5 text-sm text-[#A6AEA8] transition-all duration-300 hover:-translate-x-1 hover:bg-[#163D2D] hover:text-[#C5A46D] motion-reduce:transform-none motion-reduce:transition-none ${focusRing}`}
                        >
                            <Music2 size={14} aria-hidden="true" className="shrink-0 text-[#C5A46D] transition-transform duration-300 group-hover:scale-125" />
                            {label}
                        </Link>
                    </li>
                ))}
            </ul>
        </nav>
    );
}

export default function Footer() {
    return (
        <footer dir="rtl" className="bg-[#080D0B] px-4 pb-6 pt-16 sm:px-6">
            <div className="mx-auto max-w-7xl overflow-hidden rounded-2xl border border-[#C5A46D]/20 bg-[#101D17]">
                <PianoKeys />

                <div className="px-6 py-10 sm:px-10 lg:px-12">
                    <div className="grid gap-10 md:grid-cols-2 lg:grid-cols-4">
                        <div>
                            <ColumnTitle>درباره ما</ColumnTitle>
                            <p className="text-sm leading-8 text-[#A6AEA8]">
                                هر نوازنده‌ای از یک نُت ساده شروع کرده. ما در {BRAND} کنارت هستیم تا ساز مناسبت را انتخاب کنی، درست یاد بگیری و از مسیر موسیقی لذت ببری.
                            </p>
                        </div>

                        <LinkColumn title="لینک‌های مفید" items={usefulLinks} />
                        <LinkColumn title="دوره‌های پیشنهادی" items={courses} />

                        <div>
                            <ColumnTitle>ارتباط با ما</ColumnTitle>
                            <ul className="space-y-4 text-sm text-[#A6AEA8]">
                                <li className="flex items-center gap-3">
                                    <Headphones size={17} aria-hidden="true" className="shrink-0 text-[#C5A46D]" />
                                    <span dir="ltr">{SUPPORT_ID}</span>
                                </li>
                                <li className="flex items-center gap-3">
                                    <Mail size={17} aria-hidden="true" className="shrink-0 text-[#C5A46D]" />
                                    <a href={`mailto:${EMAIL}`} dir="ltr" className={`rounded transition-colors hover:text-[#C5A46D] ${focusRing}`}>
                                        {EMAIL}
                                    </a>
                                </li>
                            </ul>

                            <div className="mt-6 flex flex-wrap gap-2.5">
                                {socials.map(({ label, href, Icon }) => (
                                    <a
                                        key={label}
                                        href={href}
                                        target="_blank"
                                        rel="noopener noreferrer"
                                        aria-label={label}
                                        className={`flex h-10 w-10 items-center justify-center rounded-xl border border-[#C5A46D]/20 text-[#C5A46D] transition-all duration-300 hover:-translate-y-1 hover:border-[#C5A46D] hover:bg-[#163D2D] motion-reduce:transform-none motion-reduce:transition-none ${focusRing}`}
                                    >
                                        <Icon size={19} />
                                    </a>
                                ))}
                            </div>
                        </div>
                    </div>

                    <div className="mt-12 flex flex-col-reverse items-center justify-between gap-4 border-t border-[#C5A46D]/20 pt-6 text-center text-xs text-[#A6AEA8] sm:flex-row sm:text-sm">
                        <p dir="ltr">
                            Built note by note by <span className="font-medium text-[#F0EBDD]">Amir Bahar</span> <span className="text-[#C5A46D]">♪</span>
                        </p>
                        <p>
                            © تمامی حقوق مادی و معنوی این سایت برای <span className="font-bold text-[#C5A46D]">{BRAND}</span> محفوظ است.
                        </p>
                    </div>
                </div>
            </div>
        </footer>
    );
}
