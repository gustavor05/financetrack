document.addEventListener("DOMContentLoaded", function () {

    const elementoDados =
        document.getElementById("dados-dashboard");

    if (!elementoDados || typeof Chart === "undefined") {
        return;
    }

    const dados = JSON.parse(elementoDados.textContent);

    // Configurações globais

    Chart.defaults.color = "#94a3b8";

    Chart.defaults.borderColor = "#263449";

    Chart.defaults.font.family = "Segoe UI, Arial";

    Chart.defaults.font.size = 12;

    const formatarMoeda = (valor) => {

        return new Intl.NumberFormat("pt-BR", {
            style: "currency",
            currency: "BRL"
        }).format(valor);

    };

    const cores = [

        "#38bdf8",
        "#34d399",
        "#a78bfa",
        "#fbbf24",
        "#fb7185",
        "#818cf8",
        "#2dd4bf",
        "#f97316",
        "#e879f9",
        "#94a3b8"

    ];

    const configuracaoTooltip = {

        backgroundColor: "#162238",

        titleColor: "#f1f5f9",

        bodyColor: "#f1f5f9",

        borderColor: "#334155",

        borderWidth: 1,

        padding: 12,

        cornerRadius: 8

    };

    // Evolução financeira mensal

    const elementoEvolucao =
        document.getElementById("graficoEvolucao");

    if (elementoEvolucao) {

        new Chart(elementoEvolucao, {

            type: "bar",

            data: {

                labels: dados.meses,

                datasets: [

                    {
                        label: "Receitas",

                        data: dados.receitas,

                        backgroundColor: "#34d399",

                        borderRadius: 5,

                        maxBarThickness: 35,

                        order: 2
                    },

                    {
                        label: "Despesas",

                        data: dados.despesas,

                        backgroundColor: "#fb7185",

                        borderRadius: 5,

                        maxBarThickness: 35,

                        order: 2
                    },

                    {
                        type: "line",

                        label: "Saldo mensal",

                        data: dados.saldos,

                        borderColor: "#38bdf8",

                        backgroundColor: "#38bdf8",

                        borderWidth: 3,

                        tension: 0,

                        pointRadius: 4,

                        pointHoverRadius: 7,

                        order: 1
                    }

                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                interaction: {

                    mode: "index",

                    intersect: false

                },

                plugins: {

                    legend: {

                        position: "top",

                        labels: {

                            usePointStyle: true,

                            padding: 20

                        }

                    },

                    tooltip: {

                        ...configuracaoTooltip,

                        callbacks: {

                            label: function (context) {

                                return context.dataset.label
                                    + ": "
                                    + formatarMoeda(context.parsed.y);

                            }

                        }

                    }

                },

                scales: {

                    x: {

                        grid: {

                            display: false

                        }

                    },

                    y: {

                        beginAtZero: true,

                        grid: {

                            color: "#263449"

                        },

                        ticks: {

                            callback: function (value) {

                                return formatarMoeda(value);

                            }

                        }

                    }

                }

            }

        });

    }

    // Gráficos por categoria

    function criarGraficoRosca(id, categorias, valores) {

        const elemento =
            document.getElementById(id);

        if (!elemento || valores.length === 0) {
            return;
        }

        const total = valores.reduce(
            (soma, valor) => soma + valor, 0
        );

        new Chart(elemento, {

            type: "doughnut",

            data: {

                labels: categorias,

                datasets: [

                    {
                        data: valores,

                        backgroundColor: valores.map(
                            (_, index) => cores[index % cores.length]
                        ),

                        borderColor: "#111b2e",

                        borderWidth: 3,

                        hoverOffset: 8
                    }

                ]

            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                cutout: "72%",

                plugins: {

                    legend: {

                        position: "bottom",

                        labels: {

                            usePointStyle: true,

                            padding: 15

                        }

                    },

                    tooltip: {

                        ...configuracaoTooltip,

                        callbacks: {

                            label: function (context) {

                                const valor = context.parsed;

                                const percentual = total > 0
                                    ? (valor / total) * 100
                                    : 0;

                                return context.label
                                    + ": "
                                    + formatarMoeda(valor)
                                    + " ("
                                    + percentual.toLocaleString("pt-BR", {
                                        minimumFractionDigits: 2,
                                        maximumFractionDigits: 2
                                    })
                                    + "%)";

                            }

                        }

                    }

                }

            }

        });

    }

    criarGraficoRosca(

        "graficoDespesas",

        dados.categoriasDespesas,

        dados.valoresDespesas

    );

    criarGraficoRosca(

        "graficoReceitas",

        dados.categoriasReceitas,

        dados.valoresReceitas

    );

});