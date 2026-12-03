# Próxima versão do Sistema de Gestão Optométrica

Este documento reúne as mudanças acordadas para a próxima versão e as decisões que ainda estão em aberto. O escopo entregue no MVP está registrado em [Requisitos da v1](requisitos-v1.md).

## Atendimentos

### Histórico geral de atendimentos

- A aba **Atendimentos** exibe os 10 atendimentos mais recentes por data da consulta e mantém o botão **Novo atendimento** para abrir o fluxo atual de seleção do paciente.
- Quando houver mais de 10 resultados, o rodapé permite navegar entre páginas de até 10 registros.
- A busca por período aceita **Data inicial** e **Data final**, incluindo os dois dias. É possível informar apenas um dos limites. Se a data final for anterior à inicial, a tela solicita a correção.
- O filtro de origem oferece **Todas as origens**, **Particular** e as **óticas cadastradas**. Ele pode ser combinado com o período.
- Os filtros consideram todo o histórico. Aplicar ou limpar os filtros volta à primeira página. Se não houver resultados, a tela informa isso.

**Em aberto.** Definir o layout final da tabela e as ações disponíveis em cada linha.

### Queixas na ficha de novo atendimento

- Na seção **Anamnese e queixa principal**, a optometrista pode selecionar várias queixas predefinidas para agilizar o registro.
- O campo de texto livre pode ser usado sozinho ou junto com as opções selecionadas para detalhar o relato ou registrar queixas fora da lista.
- O histórico do atendimento mostra tanto as opções selecionadas quanto o texto registrado.

**Em aberto.** Definir com a optometrista quais queixas entram na lista inicial e como agrupá-las.
