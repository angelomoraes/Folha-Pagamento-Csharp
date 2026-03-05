# 💰 Calculadora de Folha de Pagamento

[cite_start]Um software de console desenvolvido em C# para automatizar e padronizar o cálculo de folhas de pagamento para o departamento de Recursos Humanos[cite: 8, 9]. 

[cite_start]Este projeto foi construído com foco em **Lógica de Programação** e **Modularização**[cite: 6], aplicando o princípio de Responsabilidade Única (SRP) para separar as regras de negócio da interface de usuário.

## 🚀 Funcionalidades

[cite_start]O sistema recebe o nome do funcionário e o salário bruto[cite: 16], realizando os seguintes cálculos de forma automática:
- [cite_start]**Validação de Entrada:** Bloqueia salários negativos ou zerados[cite: 17].
- [cite_start]**Cálculo de INSS:** Aplica as alíquotas progressivas (7.5% a 14%) com base nas faixas salariais vigentes[cite: 18, 19, 20, 21].
- [cite_start]**Cálculo de IRRF:** Calcula o imposto de renda retido na fonte, deduzindo o valor do INSS antes de aplicar a taxa[cite: 22, 23].
- [cite_start]**Geração de Holerite:** Exibe um demonstrativo detalhado no console com os descontos e o Salário Líquido final[cite: 27, 43].
- [cite_start]**Ciclo de Vida Contínuo:** Permite realizar múltiplos cálculos sem precisar reiniciar a aplicação[cite: 28, 29, 30].

## 🛠️ Tecnologias Utilizadas

- **C# / .NET**
- Paradigmas: Programação Estruturada e conceitos iniciais de separação de responsabilidades (Métodos Estáticos).

## ⚙️ Como executar o projeto

1. Certifique-se de ter o [SDK do .NET](https://dotnet.microsoft.com/download) instalado na sua máquina.
2. Clone este repositório:
   ```bash
   git clone [https://github.com/angelomoraes/Folha-Pagamento-Csharp](https://github.com/angelomoraes/Folha-Pagamento-Csharp.git)