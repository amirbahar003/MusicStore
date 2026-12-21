"use client";

import Header from "./(main)/Components/header/Header";
import HeroSection from "./(main)/Components/hero/HeroSection";

export default function HomePage() {
    const handleSearch = (value) => {
        console.log("جستجو:", value);
    };

    return (
        <div className="hero-atelier-surface min-h-screen bg-gradient-to-br from-[#211B15] via-[#10271E] to-[#71816D] text-[#F0EBDD]">
            <div className="hero-grain-layer" aria-hidden="true" />

            <div className="relative z-10">
                <Header cartCount={2} onSearch={handleSearch} />
                <main>
                    <HeroSection />
                </main>
            </div>
        </div>
    );
}
