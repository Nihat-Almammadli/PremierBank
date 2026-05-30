// Premier Bank — Dashboard Chart
// Gold monochromatic doughnut showing currency distribution

document.addEventListener('DOMContentLoaded', async function () {
    const canvas = document.getElementById('currencyChart');
    if (!canvas) return;

    try {
        const res = await fetch('/dashboard/chart-data');
        const data = await res.json();

        const hasData = data.values.some(v => v > 0);

        new Chart(canvas, {
            type: 'doughnut',
            data: {
                labels: data.labels,
                datasets: [{
                    data: hasData ? data.values : [1, 1, 1],
                    backgroundColor: [
                        'rgba(201, 168, 76, 0.85)',
                        'rgba(154, 122, 46, 0.75)',
                        'rgba(228, 201, 126, 0.65)'
                    ],
                    borderColor: [
                        '#c9a84c',
                        '#9a7a2e',
                        '#e4c97e'
                    ],
                    borderWidth: 1,
                    hoverBackgroundColor: [
                        'rgba(201, 168, 76, 1)',
                        'rgba(154, 122, 46, 1)',
                        'rgba(228, 201, 126, 1)'
                    ],
                    hoverBorderWidth: 2
                }]
            },
            options: {
                cutout: '72%',
                responsive: true,
                maintainAspectRatio: true,
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: {
                            color: 'rgba(240, 237, 232, 0.55)',
                            font: { family: 'Inter', size: 11, weight: '300' },
                            padding: 16,
                            usePointStyle: true,
                            pointStyleWidth: 8
                        }
                    },
                    tooltip: {
                        backgroundColor: '#1a1a1a',
                        borderColor: 'rgba(201,168,76,0.3)',
                        borderWidth: 1,
                        titleColor: '#c9a84c',
                        bodyColor: 'rgba(240,237,232,0.8)',
                        titleFont: { family: 'Cormorant Garamond', size: 14 },
                        bodyFont: { family: 'Inter', size: 12, weight: '300' },
                        padding: 12,
                        callbacks: {
                            label: function (ctx) {
                                if (!hasData) return ' No accounts yet';
                                const val = ctx.parsed;
                                const total = ctx.dataset.data.reduce((a, b) => a + b, 0);
                                const pct = total > 0 ? ((val / total) * 100).toFixed(1) : 0;
                                return ` ${val.toLocaleString('en-US', { minimumFractionDigits: 2 })}  (${pct}%)`;
                            }
                        }
                    }
                },
                animation: {
                    animateRotate: true,
                    duration: 900,
                    easing: 'easeInOutQuart'
                }
            }
        });
    } catch (e) {
        console.warn('Chart load failed:', e);
    }
});
