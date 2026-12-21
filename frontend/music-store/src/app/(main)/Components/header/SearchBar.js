"use client";

import { useState } from "react";
import { Search, X } from "lucide-react";

export default function SearchBar({ id = "header-search-input", value, onChange, onSearch, placeholder = "جستجوی ساز، برند و دوره آموزشی..." }) {
    const [internalQuery, setInternalQuery] = useState("");
    const [isFocused, setIsFocused] = useState(false);

    // پشتیبانی از حالت مستقل و کنترل‌شده
    const isControlled = value !== undefined;
    const query = isControlled ? value : internalQuery;

    const isFloated = isFocused || query.trim().length > 0;

    const updateQuery = (newValue) => {
        if (!isControlled) {
            setInternalQuery(newValue);
        }

        onChange?.(newValue);
    };

    const handleClear = () => {
        updateQuery("");
    };

    const handleSubmit = (e) => {
        e.preventDefault();

        const trimmedQuery = query.trim();

        if (trimmedQuery) {
            onSearch?.(trimmedQuery);
        }
    };

    return (
        <form onSubmit={handleSubmit} role="search" className="relative w-full">
            <div
                className={`relative flex min-h-[52px] items-center rounded-xl border bg-[#211B15]/90 px-4 transition-all duration-200 ease-out ${
                    isFocused ? "border-[#D0AA75] ring-1 ring-[#D0AA75]/25 shadow-[0_0_18px_rgba(208,170,117,0.08)]" : "border-[#A8794E]/45 hover:border-[#A8794E]/75"
                }`}
            >
                <Search className={`h-4 w-4 shrink-0 transition-colors duration-200 ${isFloated ? "text-[#D0AA75]" : "text-[#71816D]"}`} strokeWidth={1.75} aria-hidden="true" />

                <div className="relative mr-3 flex-1">
                    <input
                        id={id}
                        type="search"
                        value={query}
                        onFocus={() => setIsFocused(true)}
                        onBlur={() => setIsFocused(false)}
                        onChange={(e) => updateQuery(e.target.value)}
                        aria-label={placeholder}
                        className="w-full bg-transparent pt-3.5 pb-1 text-sm text-[#F1EBDD] caret-[#D0AA75] focus:outline-none [&::-webkit-search-cancel-button]:hidden"
                    />

                    <label
                        htmlFor={id}
                        className={`pointer-events-none absolute right-0 origin-right select-none transition-all duration-200 ease-out ${
                            isFloated ? "top-1 text-[11px] font-medium text-[#D0AA75]" : "top-1/2 -translate-y-1/2 text-xs text-[#A9B2A3] sm:text-sm"
                        }`}
                    >
                        {placeholder}
                    </label>
                </div>

                {query.length > 0 && (
                    <button
                        type="button"
                        onClick={handleClear}
                        aria-label="پاک کردن متن جستجو"
                        className="mr-2 flex h-7 w-7 shrink-0 items-center justify-center rounded-md text-[#A9B2A3] transition-colors duration-200 hover:bg-[#71816D]/20 hover:text-[#D0AA75]"
                    >
                        <X className="h-4 w-4" strokeWidth={1.75} />
                    </button>
                )}
            </div>
        </form>
    );
}
