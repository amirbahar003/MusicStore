
"use client";

import { Headphones, Truck, ShieldCheck } from "lucide-react";

const ANNOUNCEMENTS = [
    {
        id: "consultation",
        text: "مشاوره رایگان انتخاب ساز",
        Icon: Headphones,
    },
    {
        id: "shipping",
        text: "ارسال به سراسر کشور",
        Icon: Truck,
    },
    {
        id: "authenticity",
        text: "ضمانت اصالت کالا",
        Icon: ShieldCheck,
    },
];

export default function AnnouncementBar({ isHidden = false }) {
    return (
        <div
            className={`overflow-hidden border-b border-[#A8794E]/35 bg-[#10271E]/90 text-[#F1EBDD] backdrop-blur-md transition-all duration-300 ${
                isHidden ? "max-h-0 opacity-0 pointer-events-none border-b-0" : "max-h-12 opacity-100"
            }`}
        >
            <div className="mx-auto flex max-w-7xl items-center justify-center gap-6 px-4 py-2 text-xs sm:justify-between sm:gap-4 sm:px-6 sm:text-[13px]">
                {ANNOUNCEMENTS.map(({ id, text, Icon }) => (
                    <div key={id} className="flex items-center gap-2 whitespace-nowrap">
                        <Icon
                            className="h-3.5 w-3.5 shrink-0 text-[#D0AA75]"
                            strokeWidth={1.75}
                        />
                        <span className="font-normal tracking-tight text-[#F1EBDD]">
                            {text}
                        </span>
                    </div>
                ))}
            </div>
        </div>
    );
}
