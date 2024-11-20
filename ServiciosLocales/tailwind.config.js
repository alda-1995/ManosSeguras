/** @type {import('tailwindcss').Config} */
const plugin = require('tailwindcss/plugin')

module.exports = {
    content: [
        './Pages/**/*.cshtml',
        './Views/**/*.cshtml'
    ],
    theme: {
        extend: {
            container: {
                center: true,
                padding: {
                    DEFAULT: '1rem',
                    sm: '2rem',
                    lg: '2.5rem',
                    xl: '3rem',
                    '2xl': '5rem',
                    '3xl': "8.4rem"
                }
            },
            colors: {
                red: '#f20000',
                primary: '#574AE2',
                secondary: "#654597",
                accent: '#222A68',
                neutral: "#273E47",
                base100: "#AB81CD",
                base200: "#E2ADF2",
                yellow100: "#fbf7c2",
                brown100: "#d1d5c1",
                red100: "#e0c7ab",
                success: "#30CB83",
                warning: "#F39C12",
                danger: "#E74C3C",
                primaryTransparent: "#f5f4f1",
                bordercolor: "#edeae9",
                opacity100: "#6e6d7a",
                facebook: "#1877f2",
                twitter: "#1da1f2"
            }
        },
    },
    plugins: [
        plugin(function ({ addBase, theme }) {
            addBase({
                '.size-primary, .wysing-text h1': {
                    fontSize: "calc(32px + (36 - 32) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 500,
                    lineHeight: 1.2
                },
                '.size-secondary, .wysing-text h2': {
                    fontSize: "calc(24px + (28 - 24) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 700,
                    lineHeight: 1.2
                },
                '.size-medium, .wysing-text h3': {
                    fontSize: "calc(18px + (22 - 18) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 500,
                    lineHeight: 1.2
                },
                '.size-small, .wysing-text h4': {
                    fontSize: "calc(12px + (12 - 12) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 500,
                    lineHeight: 1.2
                },
                '.font-button': {
                    fontSize: "calc(15px + (16 - 15) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 500,
                    lineHeight: 1.2
                },
                '.font-menu': {
                    fontSize: "calc(14px + (15 - 14) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 300,
                    lineHeight: 1.2
                },
                '.parrafo, .wysing-text p, .wysing-text ul, .wysing-text ol, .wysing-text a': {
                    fontSize: "calc(15px + (16 - 15) * ((100vw - 300px) / (2300 - 300)))",
                    fontWeight: 400,
                    lineHeight: 1.2
                },
            })
        })
    ],
}