using System;
using System.Collections.Generic;
using BibliotecaEmprestimos.Models; // Assuming models like Livro, Emprestimo exist

namespace BibliotecaEmprestimos.Services
{
    public class BibliotecaService
    {
        private readonly List<Livro> _livros = new List<Livro>();
        private readonly List<Usuario> _usuarios = new List<Usuario>();
        private readonly List<Emprestimo> _emprestimos = new List<Emprestimo>();
        private int _livroIdCounter = 1;
        private int _usuarioIdCounter = 1;
        private int _emprestimoIdCounter = 1;        
        public void MenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine("\n======= Menu Biblioteca =======");
                Console.WriteLine("1. Gerenciar Livros");
                Console.WriteLine("2. Gerenciar Usuários");
                Console.WriteLine("3. Gerenciar Empréstimos");
                Console.WriteLine("0. Sair");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        GerenciarLivros();
                        break;
                    case "2":
                        GerenciarUsuarios();
                        break;
                    case "3":
                        GerenciarEmprestimos();
                        break;
                    case "0":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
            
        }
        private void GerenciarLivros()
        {
            while (true)
            {
                Console.WriteLine("\n======= Gerenciamento de Livros =======");
                Console.WriteLine("1. Adicionar Livro");
                Console.WriteLine("2. Listar Livros");
                Console.WriteLine("3. Atualizar Livro");
                Console.WriteLine("4. Remover Livro");
                Console.WriteLine("0. Voltar ao Menu Principal");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarLivro();
                        break;
                    case "2":
                        ListarLivros();
                        break;
                    case "3":
                        AtualizarLivro();
                        break;
                    case "4":
                        RemoverLivro();
                        break;
                    case "0":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        private void GerenciarUsuarios()
        {
             while (true)
            {
                Console.WriteLine("\n======= Gerenciamento de Usuários =======");
                Console.WriteLine("1. Adicionar Usuário");
                Console.WriteLine("2. Listar Usuários");
                Console.WriteLine("3. Atualizar Usuário");
                Console.WriteLine("4. Remover Usuário");
                Console.WriteLine("0. Voltar ao Menu Principal");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarUsuario();
                        break;
                    case "2":
                        ListarUsuarios();
                        break;
                    case "3":
                        AtualizarUsuario();
                        break;
                    case "4":
                        RemoverUsuario();
                        break;
                    case "0":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }
    
        private void GerenciarEmprestimos()
        {
             while (true)
            {
                Console.WriteLine("\n======= Gerenciamento de Empréstimos =======");
                Console.WriteLine("1. Adicionar Empréstimo");
                Console.WriteLine("2. Listar Empréstimos Ativos");
                Console.WriteLine("3. Devolver Livro");
                Console.WriteLine("4. Histórico de Empréstimos por Usuário");
                Console.WriteLine("0. Voltar ao Menu Principal");
                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        AdicionarEmprestimo();
                        break;
                    case "2":
                        ListarEmprestimosAtivos();
                        break;
                    case "3":
                        DevolverLivro();
                        break;
                    case "4":
                        HistóricoEmpréstimosPorUsuário();
                        break;
                    case "0":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                
                }
            }
        }        
    
        //Métodos para Gerenciar Livros
        private void AdicionarLivro()
        {
            Console.Write("Digite o título do livro: ");
            string titulo = Console.ReadLine();
            Console.Write("Digite o autor do livro: ");
            string autor = Console.ReadLine();

            _livros.Add(new Livro
            {
                Id = _livroIdCounter++,
                Titulo = titulo,
                Autor = autor
            });
            
            Console.WriteLine("Livro adicionado com sucesso!");    
         }
    
        private void ListarLivros()
        {
            Console.WriteLine("\n======= Lista de Livros =======");
            foreach (Livro livro in _livros)
            {
                string status = livro.Disponivel ? "Disponível" : "Emprestado";
                Console.WriteLine($"ID: {livro.Id} | Título: {livro.Titulo} | Autor: {livro.Autor} | Status: {status}");
            }
        }

        private void AtualizarLivro()
        {
            Console.WriteLine("Digite o ID do livro que deseja atualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Livro livro = _livros.FirstOrDefault(l => l.Id == id);
            
            if (livro != null)
            {
                Console.Write("Novo título do livro: ");
                livro.Titulo = Console.ReadLine();
                Console.Write("Novo autor do livro: ");
                livro.Autor = Console.ReadLine();
                Console.WriteLine("Livro atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

        private void RemoverLivro()
        {
            Console.WriteLine("Digite o ID do livro que deseja remover: ");
            int id = Convert.ToInt32(Console.ReadLine());
           
            _livros.RemoveAll(l => l.Id == id);
            Console.WriteLine("Livro removido com sucesso!");
          
        }

        //Métodos para Gerenciar Usuários
        private void AdicionarUsuario()
        {
            Console.Write("Digite o nome do usuário: ");
            string nome = Console.ReadLine();
            Console.Write("Digite o email do usuário: ");
            string email = Console.ReadLine();

            _usuarios.Add(new Usuario
            {
                Id = _usuarioIdCounter++,
                Nome = nome,
                Email = email
            });

            Console.WriteLine("Usuário adicionado com sucesso!");
        }

         private void ListarUsuarios()
        {
            Console.WriteLine("\n======= Lista de Usuários =======");
            foreach (Usuario usuario in _usuarios)
            {
                Console.WriteLine($"ID: {usuario.Id} | Nome: {usuario.Nome} | Email: {usuario.Email}");
            }
        }        
    
         private void AtualizarUsuario()
        {
            Console.WriteLine("Digite o ID do usuário que deseja atualizar: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Usuario usuario = _usuarios.FirstOrDefault(u => u.Id == id);
            
            if (usuario != null)
            {
                Console.Write("Novo nome do usuário: ");
                usuario.Nome = Console.ReadLine();
                Console.Write("Novo email do usuário: ");
                usuario.Email = Console.ReadLine();
                Console.WriteLine("Usuário atualizado com sucesso!");
            }
            else
            {
                Console.WriteLine("Usuário não encontrado.");
            }
        }

         private void RemoverUsuario()
        {
            Console.WriteLine("Digite o ID do usuário que deseja remover: ");
            int id = Convert.ToInt32(Console.ReadLine());

            _usuarios.RemoveAll(u => u.Id == id);
            Console.WriteLine("Usuário removido com sucesso!");
        }

        //Métodos para Gerenciar Empréstimos
        private void AdicionarEmprestimo()
        {
            Console.Write("Digite o ID do livro a ser emprestado: ");
            int livroId = Convert.ToInt32(Console.ReadLine());

            Livro livro = _livros.FirstOrDefault(l => l.Id == livroId && l.Disponivel);

            if (livro == null)
            {
                Console.WriteLine("Livro não encontrado ou indisponível para empréstimo.");
                return;
            }

            Console.Write("Digite o ID do usuário que está pegando o livro emprestado: ");
            int usuarioId = Convert.ToInt32(Console.ReadLine());

            if(!_usuarios.Any(u => u.Id == usuarioId))
            {
                Console.WriteLine("Usuário não encontrado.");
                return;
            }

            _emprestimos.Add(new Emprestimo
            {
                Id = _emprestimoIdCounter++,
                LivroId = livroId,
                UsuarioId = usuarioId,
                DataEmprestimo = DateTime.Now
            });

            livro.Disponivel = false;
            Console.WriteLine("Empréstimo registrado com sucesso!");
        }

        private void ListarEmprestimosAtivos()
        {
            List<Emprestimo> emprestimosAtivos = _emprestimos.Where(e => e.DataDevolucao == null).ToList();
            
           foreach (Emprestimo emprestimo in emprestimosAtivos)
            {
                Livro livro = _livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                Usuario usuario = _usuarios.FirstOrDefault(u => u.Id == emprestimo.UsuarioId);
                Console.WriteLine($"ID Empréstimo: {emprestimo.Id} | Livro: {livro?.Titulo} | Usuário: {usuario?.Nome} | Data Empréstimo: {emprestimo.DataEmprestimo.ToShortDateString()}");
            }
        }

        private void DevolverLivro()
        {
            Console.Write("Digite o ID do empréstimo para devolução: ");
            int emprestimoId = Convert.ToInt32(Console.ReadLine());

            Emprestimo emprestimo = _emprestimos.FirstOrDefault(e => e.Id == emprestimoId && e.DataDevolucao == null);

            if (emprestimo == null)
            {
                Console.WriteLine("Empréstimo não encontrado ou já devolvido.");
                return;
            }

            emprestimo.DataDevolucao = DateTime.Now;

            Livro livro = _livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
            if (livro != null)
            {
                livro.Disponivel = true;
            }

            Console.WriteLine("Livro devolvido com sucesso!");
        }
    
        private void HistóricoEmpréstimosPorUsuário()
        {
            Console.Write("Digite o ID do usuário para ver o histórico de empréstimos: ");
            int usuarioId = Convert.ToInt32(Console.ReadLine());

            List<Emprestimo> historico = _emprestimos.Where(e => e.UsuarioId == usuarioId).ToList();

            foreach (Emprestimo emprestimo in historico)
            {
                Livro livro = _livros.FirstOrDefault(l => l.Id == emprestimo.LivroId);
                string status = emprestimo.DataDevolucao == null ? "Ativo" : $"Devolvido em {emprestimo.DataDevolucao.Value.ToShortDateString()}";
                Console.WriteLine($"ID Empréstimo: {emprestimo.Id} | Livro: {livro?.Titulo} | Data Empréstimo: {emprestimo.DataEmprestimo.ToShortDateString()} | Status: {status}");
            }
        }

    }
}