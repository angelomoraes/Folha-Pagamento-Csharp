# 💰 Calculadora de Folha de Pagamento

Um software de console desenvolvido em C# para automatizar e padronizar o cálculo de folhas de pagamento para o departamento de Recursos Humanos. 

Este projeto foi construído com foco em **Lógica de Programação** e **Modularização**, aplicando o princípio de Responsabilidade Única (SRP) para separar as regras de negócio da interface de usuário.

## 🚀 Funcionalidades

O sistema recebe o nome do funcionário e o salário bruto, realizando os seguintes cálculos de forma automática:
- **Validação de Entrada:** Bloqueia salários negativos ou zerados.
- **Cálculo de INSS:** Aplica as alíquotas progressivas (7.5% a 14%) com base nas faixas salariais vigentes.
- **Cálculo de IRRF:** Calcula o imposto de renda retido na fonte, deduzindo o valor do INSS antes de aplicar a taxa.
- **Geração de Holerite:** Exibe um demonstrativo detalhado no console com os descontos e o Salário Líquido final.
- **Ciclo de Vida Contínuo:** Permite realizar múltiplos cálculos sem precisar reiniciar a aplicação.

## 🛠️ Tecnologias Utilizadas

- **C# / .NET**
- Paradigmas: Programação Estruturada e conceitos iniciais de separação de responsabilidades (Métodos Estáticos).

## ⚙️ Como executar o projeto

1. Certifique-se de ter o [SDK do .NET](https://dotnet.microsoft.com/download) instalado na sua máquina.
2. Clone este repositório:
   ```bash
   git clone [https://github.com/angelomoraes/Folha-Pagamento-Csharp](https://github.com/angelomoraes/Folha-Pagamento-Csharp.git)
