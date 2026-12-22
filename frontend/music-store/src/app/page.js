"use client";

import Header from "./(main)/Components/header/Header";
import HeroSection from "./(main)/Components/hero/HeroSection";

export default function HomePage() {
    const handleSearch = (value) => {
        console.log("جستجو:", value);
    };

    return (
        <div
            className="
            hero-atelier-surface
            relative
            min-h-screen
            overflow-hidden
            bg-[#080D0B]
            text-[#F0EBDD]
        "
        >
            {/* Background Texture */}
            <div className="hero-grain-layer pointer-events-none" aria-hidden="true" />

            {/* Main Content */}
            <div className="relative z-10">
                <Header cartCount={2} onSearch={handleSearch} />

                <main>
                    <HeroSection />
                </main>
            </div>
        </div>
    );
}
