// dashboard.js - Carrega dados do dashboard

const graficosDashboard = {
    frequencia: null,
    tempo: null,
    empresas: null
};

document.addEventListener('DOMContentLoaded', async function() {
    // Verifica autenticacao
    requireAuth();

    // Exibe nome do usuario
    const user = getCurrentUser();
    if (user.nome) {
        const badgeUser = document.querySelector('.badge-user');
        if (badgeUser) {
            badgeUser.textContent = `Bem-vindo, ${user.nome}`;
        }
    }

    // Carrega dados do dashboard
    await carregarDados();
});

async function carregarDados() {
    try {
        // Carrega dados do dashboard
        const dashboard = await getDashboardHoje();

        // Atualiza cards de indicadores
        atualizarIndicadores(dashboard);

        await carregarGraficos();
    } catch (error) {
        console.error('Erro ao carregar dashboard:', error);
        mostrarErro('Erro ao carregar dados do dashboard');
    }
}

function atualizarIndicadores(dashboard) {
    document.getElementById('cardPromotoresAtivos').textContent = dashboard.totalPromotoresAtivos || 0;
    document.getElementById('cardVisitasHoje').textContent = dashboard.totalVisitasHoje || 0;
    document.getElementById('cardMediaHorasDia').textContent = (dashboard.mediaHorasPorPromotor || 0).toFixed(1) + 'h';
    document.getElementById('cardTotalRegistros').textContent = dashboard.totalRegistrosUltimos30Dias || 0;
}

async function carregarGraficos() {
    if (typeof Chart === 'undefined') {
        console.warn('Chart.js nao carregado. Graficos do dashboard permaneceram desativados.');
        return;
    }

    if (!containersGraficosEstaveis()) {
        console.warn('Containers dos graficos sem altura fixa. Graficos do dashboard permaneceram desativados.');
        return;
    }

    try {
        const [visitasSemana, duracaoMedia, rankingEmpresas] = await Promise.all([
            getVisitasPorDiaSemana(),
            apiGet('/dashboard/duraomedia?limitePromotores=10'),
            apiGet('/dashboard/rankingempresa')
        ]);

        criarGraficoFrequencia(Array.isArray(visitasSemana) ? visitasSemana : []);
        criarGraficoTempo(Array.isArray(duracaoMedia) ? duracaoMedia : []);
        criarGraficoEmpresas(Array.isArray(rankingEmpresas) ? rankingEmpresas : []);
        renderizarRankingEmpresas(Array.isArray(rankingEmpresas) ? rankingEmpresas : []);
    } catch (error) {
        console.error('Erro ao carregar graficos:', error);
    }
}

function containersGraficosEstaveis() {
    return ['graficoFrequencia', 'graficoTempo', 'graficoEmpresas'].every(id => {
        const canvas = document.getElementById(id);
        const container = canvas?.parentElement;
        if (!container) return false;

        const altura = container.getBoundingClientRect().height;
        return altura >= 200 && altura <= 320;
    });
}

function destruirGrafico(chave, canvas) {
    if (graficosDashboard[chave]) {
        graficosDashboard[chave].destroy();
        graficosDashboard[chave] = null;
    }

    const graficoExistente = typeof Chart.getChart === 'function'
        ? Chart.getChart(canvas)
        : null;

    if (graficoExistente) {
        graficoExistente.destroy();
    }
}

function criarGrafico(chave, canvasId, config) {
    const canvas = document.getElementById(canvasId);
    if (!canvas || typeof Chart === 'undefined') return;

    destruirGrafico(chave, canvas);
    graficosDashboard[chave] = new Chart(canvas, config);
}

function opcoesGraficoBase(exibirLegenda = false) {
    return {
        responsive: true,
        maintainAspectRatio: false,
        resizeDelay: 150,
        animation: {
            duration: 250
        },
        plugins: {
            legend: {
                display: exibirLegenda,
                labels: {
                    color: 'rgba(255, 255, 255, 0.78)'
                }
            }
        },
        scales: {
            y: {
                beginAtZero: true,
                ticks: {
                    color: 'rgba(255, 255, 255, 0.7)'
                },
                grid: {
                    color: 'rgba(255, 255, 255, 0.1)'
                }
            },
            x: {
                ticks: {
                    color: 'rgba(255, 255, 255, 0.7)'
                },
                grid: {
                    display: false
                }
            }
        }
    };
}

function getValor(objeto, campo) {
    const campoPascal = campo.charAt(0).toUpperCase() + campo.slice(1);
    return objeto?.[campo] ?? objeto?.[campoPascal];
}

function formatarDataGrafico(valor) {
    const data = new Date(valor);
    if (Number.isNaN(data.getTime())) return String(valor || '-');

    return data.toLocaleDateString('pt-BR', {
        day: '2-digit',
        month: '2-digit'
    });
}

function criarGraficoFrequencia(dados) {
    const labels = dados.length > 0
        ? dados.map(d => formatarDataGrafico(getValor(d, 'data')))
        : ['Sem dados'];
    const values = dados.length > 0
        ? dados.map(d => Number(getValor(d, 'totalVisitas') || 0))
        : [0];

    criarGrafico('frequencia', 'graficoFrequencia', {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Visitas',
                data: values,
                backgroundColor: 'rgba(92, 140, 255, 0.6)',
                borderColor: 'rgba(92, 140, 255, 1)',
                borderRadius: 8
            }]
        },
        options: opcoesGraficoBase(false)
    });
}

function criarGraficoTempo(dados) {
    const labels = dados.length > 0
        ? dados.map(d => getValor(d, 'nomePromotor') || '-')
        : ['Sem dados'];
    const values = dados.length > 0
        ? dados.map(d => Number(Number(getValor(d, 'duracaoMediaMinutos') || 0).toFixed(2)))
        : [0];

    criarGrafico('tempo', 'graficoTempo', {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: 'Minutos',
                data: values,
                backgroundColor: 'rgba(56, 189, 248, 0.6)',
                borderColor: 'rgba(56, 189, 248, 1)',
                borderRadius: 8
            }]
        },
        options: opcoesGraficoBase(false)
    });
}

function criarGraficoEmpresas(dados) {
    const labels = dados.length > 0
        ? dados.map(d => getValor(d, 'nomeEmpresa') || '-')
        : ['Sem dados'];
    const values = dados.length > 0
        ? dados.map(d => Number(getValor(d, 'totalVisitas') || 0))
        : [0];

    criarGrafico('empresas', 'graficoEmpresas', {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                label: 'Visitas',
                data: values,
                backgroundColor: [
                    'rgba(92, 140, 255, 0.72)',
                    'rgba(56, 189, 248, 0.72)',
                    'rgba(34, 197, 94, 0.72)',
                    'rgba(251, 191, 36, 0.72)',
                    'rgba(248, 113, 113, 0.72)'
                ],
                borderColor: 'rgba(15, 35, 72, 0.96)',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            resizeDelay: 150,
            animation: {
                duration: 250
            },
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        color: 'rgba(255, 255, 255, 0.78)',
                        boxWidth: 12
                    }
                }
            }
        }
    });
}

function renderizarRankingEmpresas(dados) {
    const lista = document.getElementById('rankingEmpresas');
    if (!lista) return;

    if (dados.length === 0) {
        lista.innerHTML = '<li>Nenhum registro encontrado.</li>';
        return;
    }

    lista.innerHTML = dados.map(item => {
        const nome = getValor(item, 'nomeEmpresa') || '-';
        const total = Number(getValor(item, 'totalVisitas') || 0);
        return `<li><span>${nome}</span><strong>${total}</strong></li>`;
    }).join('');
}

function mostrarErro(mensagem) {
    const alert = document.createElement('div');
    alert.className = 'alert alert-danger alert-dismissible fade show';
    alert.innerHTML = `
        ${mensagem}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;
    const main = document.querySelector('main');
    main.insertBefore(alert, main.firstChild);
}
