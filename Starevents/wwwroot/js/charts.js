function renderChart(chartId, chartType, labels, data, colors) {
    var ctx = document.getElementById(chartId).getContext('2d');
    var config = {
        type: chartType,
        data: {
            labels: labels,
            datasets: [{
                label: chartType === 'bar' ? 'Count' : '',
                data: data,
                backgroundColor: colors || [
                    'rgba(99,102,241,0.6)', 'rgba(34,197,94,0.6)', 'rgba(239,68,68,0.6)', 'rgba(253,224,71,0.6)', 'rgba(16,185,129,0.6)', 'rgba(59,130,246,0.6)'
                ],
                borderColor: colors || [
                    'rgba(99,102,241,1)', 'rgba(34,197,94,1)', 'rgba(239,68,68,1)', 'rgba(253,224,71,1)', 'rgba(16,185,129,1)', 'rgba(59,130,246,1)'
                ],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { display: chartType !== 'bar', position: 'bottom' }
            },
            scales: chartType === 'bar' ? {
                y: { beginAtZero: true }
            } : {}
        }
    };
    new Chart(ctx, config);
}